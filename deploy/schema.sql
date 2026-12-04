SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'CarthageVisions') IS NULL CREATE DATABASE [CarthageVisions];
GO
USE [CarthageVisions];
GO

CREATE TABLE [Categories] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [NameAr] nvarchar(max) NULL,
    [NameEn] nvarchar(max) NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [Slug] nvarchar(max) NULL,
    [Description] nvarchar(500) NULL,
    [ImageId] int NULL,
    [ParentCategoryId] uniqueidentifier NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Categories_Categories_ParentCategoryId] FOREIGN KEY ([ParentCategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [DirectTransferWallet] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [Address] nvarchar(500) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_DirectTransferWallet] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Discounts] (
    [Id] uniqueidentifier NOT NULL,
    [Code] nvarchar(50) NOT NULL,
    [Value] decimal(18,2) NOT NULL,
    [Type] int NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [MaxUsageCount] int NULL,
    [UsedCount] int NOT NULL DEFAULT 0,
    [MinimumOrderAmount] decimal(18,2) NULL DEFAULT 0.0,
    [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Discounts] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [IdempotencyRecords] (
    [Id] uniqueidentifier NOT NULL,
    [Scope] nvarchar(200) NOT NULL,
    [Key] nvarchar(200) NOT NULL,
    [StatusCode] int NOT NULL,
    [ResponseJson] nvarchar(max) NOT NULL,
    [ExpiresAt] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_IdempotencyRecords] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [StorePaymentSettings] (
    [Id] uniqueidentifier NOT NULL,
    [UseTestEnvironment] bit NOT NULL,
    [MerchantId] nvarchar(64) NOT NULL,
    [TerminalId] nvarchar(64) NOT NULL,
    [SecureHashKeyEncrypted] nvarchar(1024) NOT NULL,
    [BaseUrl] nvarchar(512) NOT NULL,
    [CheckoutScriptUrl] nvarchar(512) NOT NULL,
    [CurrencyId] int NOT NULL,
    [LanguageId] int NOT NULL,
    [PaymentViewType] int NOT NULL,
    [PrimaryColor] nvarchar(32) NOT NULL,
    [ReturnUrl] nvarchar(2048) NOT NULL,
    [CancelUrl] nvarchar(2048) NOT NULL,
    [NotificationEmail] nvarchar(320) NOT NULL CONSTRAINT [DF_StorePaymentSettings_NotificationEmail] DEFAULT (N'carthage.consult9@gmail.com'),
    [OrderNotificationsEnabled] bit NOT NULL CONSTRAINT [DF_StorePaymentSettings_OrderNotificationsEnabled] DEFAULT (1),
    [PaymentNotificationsEnabled] bit NOT NULL CONSTRAINT [DF_StorePaymentSettings_PaymentNotificationsEnabled] DEFAULT (1),
    [LowStockNotificationsEnabled] bit NOT NULL CONSTRAINT [DF_StorePaymentSettings_LowStockNotificationsEnabled] DEFAULT (1),
    [UpdatedBy] nvarchar(256) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_StorePaymentSettings] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [AnalyticsSettings] (
    [Id] uniqueidentifier NOT NULL,
    [AnalyticsEnabled] bit NOT NULL CONSTRAINT [DF_AnalyticsSettings_AnalyticsEnabled] DEFAULT (1),
    [Ga4MeasurementId] nvarchar(32) NOT NULL CONSTRAINT [DF_AnalyticsSettings_Ga4MeasurementId] DEFAULT (N''),
    [MetaPixelId] nvarchar(32) NOT NULL CONSTRAINT [DF_AnalyticsSettings_MetaPixelId] DEFAULT (N''),
    [MetaCapiEnabled] bit NOT NULL CONSTRAINT [DF_AnalyticsSettings_MetaCapiEnabled] DEFAULT (0),
    [MetaCapiTokenEncrypted] nvarchar(2048) NOT NULL CONSTRAINT [DF_AnalyticsSettings_MetaCapiTokenEncrypted] DEFAULT (N''),
    [MetaTestEventCode] nvarchar(128) NOT NULL CONSTRAINT [DF_AnalyticsSettings_MetaTestEventCode] DEFAULT (N''),
    [GoogleAdsConversionId] nvarchar(64) NOT NULL CONSTRAINT [DF_AnalyticsSettings_GoogleAdsConversionId] DEFAULT (N''),
    [GoogleAdsDeveloperTokenEncrypted] nvarchar(2048) NOT NULL CONSTRAINT [DF_AnalyticsSettings_GoogleAdsDeveloperTokenEncrypted] DEFAULT (N''),
    [UpdatedBy] nvarchar(256) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_AnalyticsSettings] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [ContactSettings] (
    [Id] uniqueidentifier NOT NULL,
    [WhatsappDigits] nvarchar(32) NOT NULL CONSTRAINT [DF_ContactSettings_WhatsappDigits] DEFAULT (N''),
    [WhatsappDisplay] nvarchar(64) NOT NULL CONSTRAINT [DF_ContactSettings_WhatsappDisplay] DEFAULT (N''),
    [PhoneE164] nvarchar(32) NOT NULL CONSTRAINT [DF_ContactSettings_PhoneE164] DEFAULT (N''),
    [PhoneDisplay] nvarchar(64) NOT NULL CONSTRAINT [DF_ContactSettings_PhoneDisplay] DEFAULT (N''),
    [Email] nvarchar(320) NOT NULL CONSTRAINT [DF_ContactSettings_Email] DEFAULT (N''),
    [InstagramUrl] nvarchar(512) NOT NULL CONSTRAINT [DF_ContactSettings_InstagramUrl] DEFAULT (N''),
    [FacebookUrl] nvarchar(512) NOT NULL CONSTRAINT [DF_ContactSettings_FacebookUrl] DEFAULT (N''),
    [TiktokUrl] nvarchar(512) NOT NULL CONSTRAINT [DF_ContactSettings_TiktokUrl] DEFAULT (N''),
    [XUrl] nvarchar(512) NOT NULL CONSTRAINT [DF_ContactSettings_XUrl] DEFAULT (N''),
    [UpdatedBy] nvarchar(256) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_ContactSettings] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL,
    [Email] nvarchar(256) NOT NULL,
    [PhoneNumber] nvarchar(20) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [FirstName] nvarchar(50) NOT NULL,
    [Role] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [CategorySpecificationTemplates] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Unit] nvarchar(20) NULL,
    [IsRequired] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    [CategoryId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_CategorySpecificationTemplates] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CategorySpecificationTemplates_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Products] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(200) NOT NULL,
    [NameAr] nvarchar(max) NULL,
    [NameEn] nvarchar(max) NULL,
    [DescriptionAr] nvarchar(max) NULL,
    [DescriptionEn] nvarchar(max) NULL,
    [Slug] nvarchar(max) NULL,
    [Description] nvarchar(2000) NULL,
    [BasePrice] decimal(18,2) NOT NULL,
    [DiscountedPrice] decimal(18,2) NULL,
    [StockQuantity] int NOT NULL,
    [IsAvailable] bit NOT NULL,
    [CategoryId] uniqueidentifier NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE SET NULL
);
GO


CREATE TABLE [Addresses] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Country] nvarchar(100) NOT NULL,
    [Phone] nvarchar(20) NOT NULL,
    [Governorate] nvarchar(100) NOT NULL,
    [City] nvarchar(100) NOT NULL,
    [Street] nvarchar(200) NOT NULL,
    [PostalCode] nvarchar(20) NULL,
    [Description] nvarchar(2000) NULL,
    [IsDefault] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Addresses] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Addresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Carts] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Carts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Carts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [PasswordResetTokens] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Token] nvarchar(500) NOT NULL,
    [ResetCode] nvarchar(6) NULL,
    [ExpiryDate] datetime2 NOT NULL,
    [IsUsed] bit NOT NULL DEFAULT CAST(0 AS bit),
    [IsRevoked] bit NOT NULL DEFAULT CAST(0 AS bit),
    [UsedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_PasswordResetTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PasswordResetTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [RefreshTokens] (
    [Id] uniqueidentifier NOT NULL,
    [Token] nvarchar(512) NOT NULL,
    [ExpiryDate] datetime2 NOT NULL,
    [IsRevoked] bit NOT NULL,
    [IsUsed] bit NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Wishlists] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Wishlists] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Wishlists_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Images] (
    [Id] uniqueidentifier NOT NULL,
    [FileName] nvarchar(255) NOT NULL,
    [Url] nvarchar(900) NOT NULL,
    [AltText] nvarchar(200) NULL,
    [IsDefault] bit NOT NULL,
    [ProductId] uniqueidentifier NULL,
    [CategoryId] uniqueidentifier NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Images] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Images_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Images_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [ProductSpecifications] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Value] nvarchar(500) NULL,
    [Unit] nvarchar(50) NULL,
    [DisplayOrder] int NOT NULL DEFAULT 0,
    [ProductId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_ProductSpecifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ProductSpecifications_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Videos] (
    [Id] uniqueidentifier NOT NULL,
    [FileName] nvarchar(max) NULL,
    [Url] nvarchar(max) NULL,
    [ExternalUrl] nvarchar(max) NULL,
    [Type] int NOT NULL,
    [AltText] nvarchar(max) NULL,
    [ProductId] uniqueidentifier NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Videos] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Videos_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Orders] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Status] int NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [DiscountAmount] decimal(18,2) NULL,
    [OrderNumber] nvarchar(max) NULL,
    [ShippingAddressId] uniqueidentifier NULL,
    [PaymentMethod] int NULL,
    [DiscountId] uniqueidentifier NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_Addresses_ShippingAddressId] FOREIGN KEY ([ShippingAddressId]) REFERENCES [Addresses] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Orders_Discounts_DiscountId] FOREIGN KEY ([DiscountId]) REFERENCES [Discounts] ([Id]) ON DELETE SET NULL,
    CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id])
);
GO


CREATE TABLE [CartItems] (
    [Id] uniqueidentifier NOT NULL,
    [CartId] uniqueidentifier NOT NULL,
    [ProductId] uniqueidentifier NOT NULL,
    [Quantity] int NOT NULL,
    [BasePrice] decimal(18,2) NOT NULL,
    [DiscountedUnitPrice] decimal(18,2) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_CartItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CartItems_Carts_CartId] FOREIGN KEY ([CartId]) REFERENCES [Carts] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_CartItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [WishlistItems] (
    [Id] uniqueidentifier NOT NULL,
    [WishlistId] uniqueidentifier NOT NULL,
    [ProductId] uniqueidentifier NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_WishlistItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_WishlistItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_WishlistItems_Wishlists_WishlistId] FOREIGN KEY ([WishlistId]) REFERENCES [Wishlists] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [DirectTransfer] (
    [Id] uniqueidentifier NOT NULL,
    [OrderId] uniqueidentifier NOT NULL,
    [WalletId] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [ProofImagePath] nvarchar(500) NOT NULL,
    [CustomerNotes] nvarchar(1000) NOT NULL,
    [Status] int NOT NULL,
    [SubmittedAt] datetime2 NOT NULL,
    [VerifiedAt] datetime2 NULL,
    [AdminNotes] nvarchar(1000) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_DirectTransfer] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DirectTransfer_DirectTransferWallet_WalletId] FOREIGN KEY ([WalletId]) REFERENCES [DirectTransferWallet] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DirectTransfer_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_DirectTransfer_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);
GO


CREATE TABLE [OrderItems] (
    [Id] uniqueidentifier NOT NULL,
    [OrderId] uniqueidentifier NOT NULL,
    [ProductId] uniqueidentifier NOT NULL,
    [Quantity] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [DiscountedUnitPrice] decimal(18,2) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Payments] (
    [Id] uniqueidentifier NOT NULL,
    [OrderId] uniqueidentifier NULL,
    [TransactionId] nvarchar(50) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    [Method] int NOT NULL,
    [Currency] nvarchar(3) NOT NULL,
    [ProcessedAt] datetime2 NULL,
    [ErrorMessage] nvarchar(500) NULL,
    [ProviderReference] nvarchar(100) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Payments_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_Addresses_UserId] ON [Addresses] ([UserId]);
GO


CREATE INDEX [IX_CartItems_CartId] ON [CartItems] ([CartId]);
GO


CREATE INDEX [IX_CartItems_ProductId] ON [CartItems] ([ProductId]);
GO


CREATE INDEX [IX_Carts_UserId] ON [Carts] ([UserId]);
GO


CREATE INDEX [IX_Categories_ParentCategoryId] ON [Categories] ([ParentCategoryId]);
GO


CREATE INDEX [IX_CategorySpecificationTemplates_CategoryId] ON [CategorySpecificationTemplates] ([CategoryId]);
GO


CREATE INDEX [IX_CategorySpecificationTemplates_CategoryId_DisplayOrder] ON [CategorySpecificationTemplates] ([CategoryId], [DisplayOrder]);
GO


CREATE INDEX [IX_DirectTransfer_OrderId] ON [DirectTransfer] ([OrderId]);
GO


CREATE INDEX [IX_DirectTransfer_UserId] ON [DirectTransfer] ([UserId]);
GO


CREATE INDEX [IX_DirectTransfer_WalletId] ON [DirectTransfer] ([WalletId]);
GO


CREATE INDEX [IX_IdempotencyRecords_ExpiresAt] ON [IdempotencyRecords] ([ExpiresAt]);
GO


CREATE UNIQUE INDEX [IX_IdempotencyRecords_Scope_Key] ON [IdempotencyRecords] ([Scope], [Key]);
GO


CREATE UNIQUE INDEX [IX_Images_CategoryId] ON [Images] ([CategoryId]) WHERE [CategoryId] IS NOT NULL;
GO


CREATE INDEX [IX_Images_ProductId] ON [Images] ([ProductId]);
GO


CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);
GO


CREATE INDEX [IX_OrderItems_ProductId] ON [OrderItems] ([ProductId]);
GO


CREATE INDEX [IX_Orders_DiscountId] ON [Orders] ([DiscountId]);
GO


CREATE INDEX [IX_Orders_ShippingAddressId] ON [Orders] ([ShippingAddressId]);
GO


CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);
GO


CREATE INDEX [IX_PasswordResetTokens_ExpiryDate] ON [PasswordResetTokens] ([ExpiryDate]);
GO


CREATE UNIQUE INDEX [IX_PasswordResetTokens_Token] ON [PasswordResetTokens] ([Token]);
GO


CREATE INDEX [IX_PasswordResetTokens_UserId_ResetCode] ON [PasswordResetTokens] ([UserId], [ResetCode]);
GO


CREATE UNIQUE INDEX [IX_Payments_OrderId] ON [Payments] ([OrderId]) WHERE [OrderId] IS NOT NULL;
GO


CREATE UNIQUE INDEX [IX_Payments_TransactionId] ON [Payments] ([TransactionId]);
GO


CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO


CREATE INDEX [IX_ProductSpecification_ProductId_DisplayOrder] ON [ProductSpecifications] ([ProductId], [DisplayOrder]);
GO


CREATE UNIQUE INDEX [IX_RefreshTokens_Token] ON [RefreshTokens] ([Token]);
GO


CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO


CREATE UNIQUE INDEX [IX_Users_PhoneNumber] ON [Users] ([PhoneNumber]);
GO


CREATE INDEX [IX_Videos_ProductId] ON [Videos] ([ProductId]);
GO


CREATE INDEX [IX_WishlistItems_ProductId] ON [WishlistItems] ([ProductId]);
GO


CREATE INDEX [IX_WishlistItems_WishlistId] ON [WishlistItems] ([WishlistId]);
GO


CREATE UNIQUE INDEX [IX_Wishlists_UserId] ON [Wishlists] ([UserId]);
GO

-- Authoritative session row. cv_sid is only an opaque cookie carrier.
IF OBJECT_ID(N'[Sessions]', N'U') IS NULL
BEGIN
CREATE TABLE [Sessions] (
    [Id] uniqueidentifier NOT NULL,
    [Sid] nvarchar(128) NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Role] nvarchar(64) NOT NULL,
    [Lang] nvarchar(8) NOT NULL,
    [Revision] nvarchar(64) NOT NULL,
    [ExpiresAt] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Sessions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Sessions_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE
);
CREATE UNIQUE INDEX [IX_Sessions_Sid] ON [Sessions] ([Sid]);
CREATE INDEX [IX_Sessions_UserId] ON [Sessions] ([UserId]);
END;
GO


