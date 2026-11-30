SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
IF DB_ID(N'CarthageVisions') IS NULL CREATE DATABASE [CarthageVisions];
GO
USE [CarthageVisions];
GO

-- Authoritative session row. Safe to apply to an existing production database.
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
