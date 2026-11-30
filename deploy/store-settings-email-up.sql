SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
USE [CarthageVisions];
GO

-- Owner notification settings. Safe to apply more than once.
IF OBJECT_ID(N'[StorePaymentSettings]', N'U') IS NOT NULL
BEGIN
    IF COL_LENGTH(N'[StorePaymentSettings]', N'NotificationEmail') IS NULL
    BEGIN
        ALTER TABLE [StorePaymentSettings]
        ADD [NotificationEmail] nvarchar(320) NOT NULL
            CONSTRAINT [DF_StorePaymentSettings_NotificationEmail] DEFAULT (N'carthage.consult9@gmail.com');
    END;

    IF COL_LENGTH(N'[StorePaymentSettings]', N'OrderNotificationsEnabled') IS NULL
    BEGIN
        ALTER TABLE [StorePaymentSettings]
        ADD [OrderNotificationsEnabled] bit NOT NULL
            CONSTRAINT [DF_StorePaymentSettings_OrderNotificationsEnabled] DEFAULT (1);
    END;

    IF COL_LENGTH(N'[StorePaymentSettings]', N'PaymentNotificationsEnabled') IS NULL
    BEGIN
        ALTER TABLE [StorePaymentSettings]
        ADD [PaymentNotificationsEnabled] bit NOT NULL
            CONSTRAINT [DF_StorePaymentSettings_PaymentNotificationsEnabled] DEFAULT (1);
    END;

    IF COL_LENGTH(N'[StorePaymentSettings]', N'LowStockNotificationsEnabled') IS NULL
    BEGIN
        ALTER TABLE [StorePaymentSettings]
        ADD [LowStockNotificationsEnabled] bit NOT NULL
            CONSTRAINT [DF_StorePaymentSettings_LowStockNotificationsEnabled] DEFAULT (1);
    END;
END;
GO
