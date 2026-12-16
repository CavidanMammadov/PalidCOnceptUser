using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PalidArt.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FurnitureOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Heç bir sütun və ya cədvəl silinmir. İki layihə eyni bazaya baxa bildiyi üçün skript idempotentdir.
            // Köhnə çatdırılma/ödəniş sütunları qalır, sadəcə NULL qəbul edir ki, yeni sifariş yazıla bilsin.
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'dbo.Orders') IS NOT NULL
BEGIN
    DECLARE @sql nvarchar(max) = N'';
    SELECT @sql += N'ALTER TABLE dbo.Orders ALTER COLUMN ' + QUOTENAME(c.name) + N' ' + t.name +
        CASE
            WHEN t.name = N'nvarchar' THEN N'(' + CASE c.max_length WHEN -1 THEN N'max' ELSE CAST(c.max_length / 2 AS nvarchar(10)) END + N')'
            WHEN t.name = N'decimal' THEN N'(' + CAST(c.precision AS nvarchar(10)) + N',' + CAST(c.scale AS nvarchar(10)) + N')'
            ELSE N''
        END + N' NULL;'
    FROM sys.columns c
    JOIN sys.types t ON t.user_type_id = c.user_type_id
    WHERE c.object_id = OBJECT_ID(N'dbo.Orders') AND c.is_nullable = 0
      AND c.name IN (N'RecipientPhone', N'DeliveryMethod', N'DeliveryAdress', N'DeliveryTime', N'DeliveryInterval',
                     N'CardMessage', N'IsAnonymous', N'ItemsTotal', N'DeliveryFee');
    EXEC sp_executesql @sql;
END

IF OBJECT_ID(N'dbo.OrderItems') IS NOT NULL AND COL_LENGTH(N'dbo.OrderItems', N'AdditionalNotes') IS NULL
    ALTER TABLE dbo.OrderItems ADD AdditionalNotes nvarchar(max) NULL;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Qəsdən boşdur: Up heç bir məlumat silmir.
        }
    }
}
