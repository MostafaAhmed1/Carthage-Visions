SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
USE [CarthageVisions];
GO

-- Owner-managed contact channels (WhatsApp / call / social pages).
-- Safe to apply more than once to an existing production database.
IF OBJECT_ID(N'[ContactSettings]', N'U') IS NULL
BEGIN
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
END;
GO
