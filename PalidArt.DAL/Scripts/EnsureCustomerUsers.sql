/*
   Customer OTP authentication uses dbo.Users.
   dbo.AdminUsers is deliberately not changed: it belongs to the separate
   administration authentication domain.

   This script is idempotent and is intended for the production database whose
   migration history predates the current PalidArt migration set.
*/
IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users]
    (
        [Id]                    uniqueidentifier NOT NULL,
        [UserName]              nvarchar(100) NULL,
        [FullName]              nvarchar(200) NULL,
        [Email]                 nvarchar(320) NULL,
        [PhoneNumber]           nvarchar(32) NULL,
        [RefreshToken]          nvarchar(max) NULL,
        [RefreshTokenExpiredAt] datetime2 NULL,
        [CreatedBy]             nvarchar(max) NULL,
        [CreatedAt]             datetime2 NOT NULL,
        [LastModifiedBy]        nvarchar(max) NULL,
        [LastModifiedAt]        datetime2 NULL,
        [DeletedBy]             nvarchar(max) NULL,
        [DeletedAt]             datetime2 NULL,
        [IsDeleted]             bit NOT NULL,

        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'[dbo].[Users]')
      AND name = N'IX_Users_Email'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_Email]
        ON [dbo].[Users] ([Email])
        WHERE [Email] IS NOT NULL;
END;

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'[dbo].[Users]')
      AND name = N'IX_Users_PhoneNumber'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Users_PhoneNumber]
        ON [dbo].[Users] ([PhoneNumber])
        WHERE [PhoneNumber] IS NOT NULL;
END;
