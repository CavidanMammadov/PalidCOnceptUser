# Frontend üçün təlimat (Palid — mebel saytı + admin panel)

Nümunələr React + TypeScript üçündür. Başqa texnologiyada sorğular eyni qalır.

| API | Lokal ünvan | Kim istifadə edir |
|---|---|---|
| Müştəri API (`PalidCOnceptUser`) | `http://localhost:5048` | Sayt |
| Admin API (`PalidConcept`) | `http://localhost:5049` | Admin panel |

**Əvvəlcə Admin API-ni işə salın** (bazanı və cədvəlləri o yaradır), sonra müştəri API-ni.
Swagger: hər iki ünvanda `/swagger`.

Saytda **ödəniş və çatdırılma yoxdur**: səbət → "Sifarişi rəsmiləşdir" və ya "WhatsApp ilə sifariş".

---

## 1. Ümumi qaydalar

### Cavab formatları
Bəzi endpoint-lər birbaşa massiv/obyekt, bəziləri zərf qaytarır:

```ts
interface Response<T> { data: T | null; message: string | null; statusCode: number; isSuccess: boolean; errors: string[] | null; }
```

Xətalar **iki** formatda gəlir:
- biznes xətası: yuxarıdakı zərf (`message`);
- forma validasiyası (400): `{ title, status: 400, errors: { CustomerName: ["..."] } }`.

```ts
export function errorText(e: any): string {
  const d = e.response?.data;
  if (e.response?.status === 429) return 'Çox sayda cəhd. Bir dəqiqə sonra yenidən yoxlayın.';
  if (d?.errors && !Array.isArray(d.errors)) return Object.values<string[]>(d.errors).flat().join('\n');
  return d?.message ?? 'Xəta baş verdi';
}
```

### Spam limiti
`send-otp`, `checkout`, əlaqə forması və rəy: bir IP-dən dəqiqədə 5 sorğu (429). Düyməni sorğu bitənə qədər deaktiv edin.

### Dil
`Accept-Language: az | en | ru` (və ya `?lang=`). Məhsul, kateqoriya, səbət, seçilmişlər və otaq nöqtələrindəki adlar bu dildə gəlir. Dil dəyişəndə sorğuları yeniləyin.

---

## 2. Sayt (müştəri)

### 2.1 HTTP klient
Qonaq səbəti **HttpOnly cookie** ilə tanınır, ona görə `withCredentials: true` mütləqdir. `guestId` saxlamaq lazım deyil.

```ts
import axios from 'axios';

export const api = axios.create({ baseURL: import.meta.env.VITE_API_URL, withCredentials: true });

let refreshing: Promise<void> | null = null;

async function refresh() {
  const rt = localStorage.getItem('refreshToken');
  // body JSON string-dir (obyekt deyil)
  const { data } = await axios.post(`${api.defaults.baseURL}/api/Auth/refresh-token`, JSON.stringify(rt),
    { headers: { 'Content-Type': 'application/json' }, withCredentials: true });
  save(data.data);
}

export function save(s: { accessToken: string; refreshToken: string; accessTokenExpireAt: string; name: string }) {
  localStorage.setItem('accessToken', s.accessToken);
  localStorage.setItem('refreshToken', s.refreshToken);
  localStorage.setItem('expiresAt', s.accessTokenExpireAt);
  localStorage.setItem('name', s.name);
}

api.interceptors.request.use(async (config) => {
  const exp = localStorage.getItem('expiresAt');
  // Səbət endpoint-ləri vaxtı bitmiş tokeni qonaq kimi qəbul edir, ona görə əvvəlcədən yeniləyirik
  if (exp && Date.parse(exp) - Date.now() < 60_000) {
    refreshing ??= refresh().catch(() => localStorage.clear()).finally(() => { refreshing = null; });
    await refreshing;
  }
  const token = localStorage.getItem('accessToken');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  config.headers['Accept-Language'] = localStorage.getItem('lang') ?? 'az';
  return config;
});
```

Production-da sayt və API fərqli domendədirsə, API **HTTPS** olmalıdır və saytın ünvanı `Cors:AllowedOrigins`-ə yazılmalıdır (əks halda cookie getmir).

### 2.2 Səbət

| Metod | URL | Body |
|---|---|---|
| GET | `/api/Baskets` | – |
| POST | `/api/Baskets/items` | `{ productId, quantity, additionalNotes? }` |
| PUT | `/api/Baskets/items/{itemId}` | `{ quantity }` (1–100) |
| DELETE | `/api/Baskets/items/{itemId}` | – |
| DELETE | `/api/Baskets/clear` | – |

```ts
interface BasketItem {
  id: string; productId: string; productName: string; productImageUrl: string | null;
  additionalNotes: string | null;   // rəng, ölçü və s.
  isAvailable: boolean;             // false → "satışda yoxdur", silinməlidir
  unitPrice: number; quantity: number; totalPrice: number;
}
interface Basket { id: string; items: BasketItem[]; grandTotal: number; }
```
`GET`, `POST`, `PUT` → `Response<Basket>`. Silmədən sonra səbəti yenidən çəkin.

### 2.3 Sifarişi rəsmiləşdir
`POST /api/Orders/checkout` (giriş tələb etmir)

```json
{ "customerName": "Ad Soyad", "customerPhone": "+994501234567", "customerNotes": "istəyə bağlı" }
```
Cavab:
```json
{ "data": { "orderId": "…", "orderNumber": "D06B3074", "totalAmount": 2997, "status": "Pending" },
  "isSuccess": true, "message": "Sifarişiniz qəbul olundu. Sizinlə əlaqə saxlanılacaq." }
```
Server email göndərir, admin panelə bildiriş düşür, səbət boşalır. Uğurdan sonra sifariş nömrəsini göstərin və səbət sayğacını sıfırlayın.
Satışdan çıxmış məhsul varsa 400 qayıdır — mesajı göstərib səbəti yeniləyin.

### 2.4 WhatsApp ilə sifariş
`GET /api/Orders/whatsapp` → `Response<{ url: string; message: string; totalAmount: number }>`

`url` hazır `wa.me` linkidir, içində qaimə var (məhsul, say, qiymət, qeyd, cəmi).

```ts
async function orderViaWhatsApp() {
  const win = window.open('', '_blank');          // popup bloklanmasın deyə sorğudan əvvəl açılır
  try {
    const { data } = await api.get('/api/Orders/whatsapp');
    if (win) win.location.href = data.data.url; else window.location.href = data.data.url;
  } catch (e) { win?.close(); alert(errorText(e)); }
}
```
Bu yol bazada sifariş yaratmır və səbəti boşaltmır. İstəsəniz sonra "Səbəti təmizlə" təklif edin.

### 2.5 Giriş (OTP)
| Metod | URL | Body |
|---|---|---|
| POST | `/api/Auth/send-otp` | `{ identifier }` — email və ya telefon |
| POST | `/api/Auth/verify-otp` | `{ identifier, code }` → `Response<{ name, accessToken, refreshToken, accessTokenExpireAt }>` |
| POST | `/api/Auth/refresh-token` | `"refreshToken"` (JSON string) |
| POST | `/api/Auth/logout` | – (token ilə) |

`send-otp` artıq **kodu cavabda qaytarmır** — kod yalnız email/SMS ilə gəlir.
Girişdən sonra qonaq səbəti istifadəçiyə avtomatik birləşir: sadəcə səbəti yenidən çəkin.

### 2.6 Məhsul və digər səhifələr
| URL | Cavab |
|---|---|
| `GET /api/Products` | massiv |
| `GET /api/Products/GetWithPagination?take=12&page=1` | massiv |
| `GET /api/Products/category-products?categoryId=&minPrice=&maxPrice=&search=&sortBy=` | `Response<massiv>`; `sortBy`: `Default`, `NameAsc`, `NameDesc` |
| `GET /api/Products/{id}` | obyekt: `…, categoryId, categoryName, isInWishlist, images:[{imageUrl}]` |
| `GET /api/Categories`, `/api/Categories/filtered`, `/api/Categories/{id}` | massiv / obyekt (`filtered` = içində məhsul olanlar) |
| `GET /api/Rooms`, `/api/Rooms/{id}` | otaqlar; detalda `images`, `hotspots` (`x`, `y`, `productId`, `productName`, `productDisplayPrice`) |
| `GET /api/Sliders`, `/api/Blogs`, `/api/Blogs/GetWithPagination?take=&page=`, `/api/TeamMembers`, `/api/Testimonials` | massiv |
| `GET /api/ContactInfos/contact-info` | `Response<{ phoneNumber: string[], email, address, instagramLink, facebookLink, … }>` (admin hələ doldurmayıbsa 404) |
| `POST /api/Contact` | `{ firstName, lastName, email, phone, message }` |
| `POST /api/Testimonials` | `{ fullName, city, comment, rating }` (rating 1–5) → 201 |

Diqqət: **siyahıda** sahələr `catagoryId` / `catagoryName` (yazılış belədir), **detalda** `categoryId` / `categoryName`.

Seçilmişlər (yalnız giriş etmiş istifadəçi, əks halda 401):
`GET /api/Wishlists` → `Response<{ id, products: [...] }>`; `POST /api/Wishlists/{productId}` əlavə edir/silir.

### 2.7 Saytdan silinməli olanlar
- Ödəniş səhifəsi, ödəniş uğurlu/uğursuz səhifələri, Kapital Bank yönləndirməsi
- Çatdırılma ünvanı, tarixi, haqqı, alıcı telefonu
- Ölçü (`selectedSize`), şar, hədiyyə seçimləri — əvəzinə `additionalNotes`
- "Sifariş tarixçəsi" səhifəsi (belə endpoint yoxdur)

---

## 3. Admin panel

### 3.1 Token artıq hər yerdə məcburidir
`sign-in` və `refresh-token`-dən başqa **bütün** admin sorğuları `Authorization: Bearer <token>` tələb edir (əvvəl bir çoxu açıq idi). 401 gələndə refresh edin, alınmasa login səhifəsinə yönləndirin.

| Metod | URL | Body |
|---|---|---|
| POST | `/api/Auth/sign-in` | JSON `{ email, password }` |
| POST | `/api/Auth/refresh-token` | **form-data** `refreshToken` |
| POST | `/api/Auth/logout` | – |

### 3.2 Sifarişlər (yeni bölmə)
| Metod | URL | Cavab |
|---|---|---|
| GET | `/api/Orders?status=&page=1&pageSize=20` | `{ items:[{id, orderNumber, customerName, customerPhone, totalAmount, status, itemCount, createdAt}], total, page, pageSize }` |
| GET | `/api/Orders/{id}` | `…, customerNotes, items:[{productId, name, imageUrl, quantity, unitPrice, total, notes}]` |
| PATCH | `/api/Orders/{id}/status` | JSON `{ "status": "Confirmed" }` |

Statuslar: `Pending` (yeni), `Confirmed` (təsdiqləndi), `Paid` (ödənildi), `Delivered` (təhvil verildi), `Cancelled` (ləğv).
**Dashboard satışları yalnız `Confirmed`, `Paid`, `Delivered` sifarişləri sayır**, ona görə status dəyişmə düyməsi vacibdir.

### 3.3 Bildirişlər
| Metod | URL |
|---|---|
| GET | `/api/Notifications` → `{ items, total, unreadCount, page, pageSize }` |
| GET | `/api/Notifications/unread-count` |
| POST | `/api/Notifications/{id}/read`, `/api/Notifications/read-all` |

Canlı bildiriş (`npm i @microsoft/signalr`):
```ts
const hub = new signalR.HubConnectionBuilder()
  .withUrl(`${ADMIN_API}/hubs/notifications`, { accessTokenFactory: () => localStorage.getItem('accessToken') ?? '' })
  .withAutomaticReconnect()
  .build();

hub.on('NewOrder', (n) => { /* n.title, n.message, n.orderId, n.customerName, n.customerPhone, n.items, n.emailSent */ });
await hub.start();
```
Qoşulanda və yenidən qoşulanda siyahını API-dən də çəkin ki, buraxılan bildiriş qalmasın.

### 3.4 Digər bölmələr — nə dəyişib
- **Fayl olan formalar** `multipart/form-data` göndərilməlidir. Məhsul yeniləmə (`PUT /api/Products/{id}`) də: `Name, Description, Price, DiscountedPrice, CategoryId, ImageUrl (fayl, istəyə bağlı), Images (fayllar)`.
- `GET /api/Products/{id}` indi `categoryName` və `images:[{id,imageUrl}]` qaytarır. Şəkil silmək: `DELETE /api/Products/DeleteImage?id={imageId}`.
- **Slider və blog yeniləmədə şəkil artıq məcburi deyil** (göndərilməsə köhnəsi qalır): `PUT /api/Sliders?id=`, `PUT /api/Blogs?id=`.
- Əlaqə məlumatı: `GET/PUT /api/ContactInfos/contact-info` (ilk `PUT` qeydi yaradır). Göndərilən: `{ phoneNumber: string[], email, address, instagramLink: string[], facebookLink, linkedInLink, youtubeLink }`.
- **Birinci telefon nömrəsi WhatsApp sifarişləri üçün istifadə olunur** — beynəlxalq formatda yazdırın (`+994 50 …`). Formada bunu qeyd edin.
- Dashboard-da çatdırılma haqqı və ödəniş statusu sahələri silinib (`totalDeliveryFees`, `paymentsByStatus`).
- Admin xəta cavabları artıq camelCase-dir (`message`, `errors`, `statusCode`).
