SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
USE [CarthageVisions];
GO

-- Owner-managed analytics settings (GA4 + Meta Pixel/CAPI + Google Ads).
-- Safe to apply more than once to an existing production database.
IF OBJECT_ID(N'[AnalyticsSettings]', N'U') IS NULL
BEGIN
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
END;
GO
