namespace PalidArt.BL.Exceptions.Common;
public interface IBaseException
{
    int StatusCode { get; }
}

public class InvalidUserCredentialsException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 900;

    public InvalidUserCredentialsException() : base("Daxil edilmiş Email və ya şifrə yanlışdır.")
    {
    }

    public InvalidUserCredentialsException(string message) : base(message)
    {
    }
}

public class NoOperationExecutedException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 903;

    public NoOperationExecutedException() : base("Əməliyyat icra olunmadı.")
    {
    }

    public NoOperationExecutedException(string message) : base(message)
    {
    }
}

public class CacheException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 904;

    public CacheException(string message) : base(message)
    {
    }
}

public class PasswordReuseNotAllowedException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 906;

    public PasswordReuseNotAllowedException(string message) : base(message)
    {
    }
}

public class ObjectAlreadyExistsWithData : Exception, IBaseException
{
    public int StatusCode { get; set; } = 907;

    public ObjectAlreadyExistsWithData(string message) : base(message)
    {
    }
}

public class AlreadyExistsException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 908;

    public AlreadyExistsException() : base("Məlumat artıq mövcuddur.")
    {
    }

    public AlreadyExistsException(string message) : base(message)
    {
    }

    public AlreadyExistsException(string message, Exception innerException) : base(message, innerException)
    {
    }
}

public class UserIsDeactivatedException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 910;

    public UserIsDeactivatedException() : base("Hesabınız deaktiv edilmişdir. Zəhmət olmasa sistem administratoru ilə əlaqə saxlayın.")
    {
    }
}

public class UserIsNotActiveException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 911;
    public Guid UserId { get; set; }

    public UserIsNotActiveException() : base("İstifadəçi deaktiv edilmişdir. Davam etmək üçün əvvəlcə istifadəçini aktivləşdirməlisiniz.")
    {
    }

    public UserIsNotActiveException(string message) : base(message)
    {
    }
}
public class SmsSendingFailedException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 912;
    public SmsSendingFailedException() : base("SMS göndərilərkən xəta baş verdi.")
    {
    }
}
public class UserBlockedException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 913;
    public TimeSpan BlockDuration { get; set; }

    public UserBlockedException(TimeSpan blockDuration)
        : base($"Çox sayda yanlış giriş cəhdi. Hesabınız {(int)blockDuration.TotalMinutes} dəqiqəlik bloklanmışdır.")
    {
        BlockDuration = blockDuration;
    }

    public UserBlockedException(string message) : base(message)
    {
    }
}

public class TooManyRequestsException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 914;

    public TooManyRequestsException() : base("Həddindən artıq sorğu sayı. Zəhmət olmasa gözləyin!")
    {
    }

    public TooManyRequestsException(string message) : base(message)
    {
    }
}

public class NotFoundException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 999;

    public NotFoundException(string message) : base(message)
    {
    }
}
public class PaymentException : Exception, IBaseException
{
    public int StatusCode { get; set; } = 915; 

    public PaymentException() : base("Ödəniş zamanı xəta baş verdi.")
    {
    }

    public PaymentException(string message) : base(message)
    {
    }

    public PaymentException(string message, Exception innerException) : base(message, innerException)
    {
    }
}