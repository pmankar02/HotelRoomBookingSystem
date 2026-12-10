SET ANSI_NULLS ON;
GO
SET QUOTED_IDENTIFIER ON;
GO
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FullName] nvarchar(100) NOT NULL,
        [PhoneNumber] nvarchar(20) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [RoomTypes] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(50) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_RoomTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [Rooms] (
        [Id] int NOT NULL IDENTITY,
        [RoomNumber] nvarchar(20) NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [RoomTypeId] int NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [PricePerNight] decimal(18,2) NOT NULL,
        [MaxOccupancy] int NOT NULL,
        [ImageUrl] nvarchar(300) NOT NULL,
        [Amenities] nvarchar(500) NOT NULL,
        [Status] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Rooms] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Rooms_RoomTypes_RoomTypeId] FOREIGN KEY ([RoomTypeId]) REFERENCES [RoomTypes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE TABLE [Bookings] (
        [Id] int NOT NULL IDENTITY,
        [BookingReference] nvarchar(30) NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [RoomId] int NOT NULL,
        [CheckInDate] date NOT NULL,
        [CheckOutDate] date NOT NULL,
        [NumberOfGuests] int NOT NULL,
        [NumberOfNights] int NOT NULL,
        [PricePerNight] decimal(18,2) NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [BookingStatus] int NOT NULL,
        [SpecialRequests] nvarchar(500) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NOT NULL,
        [CancelledAt] datetime2 NULL,
        CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Bookings_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bookings_Rooms_RoomId] FOREIGN KEY ([RoomId]) REFERENCES [Rooms] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Bookings_BookingReference] ON [Bookings] ([BookingReference]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bookings_RoomId_CheckInDate_CheckOutDate_BookingStatus] ON [Bookings] ([RoomId], [CheckInDate], [CheckOutDate], [BookingStatus]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bookings_UserId_CreatedAt] ON [Bookings] ([UserId], [CreatedAt]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Rooms_RoomNumber] ON [Rooms] ([RoomNumber]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Rooms_RoomTypeId] ON [Rooms] ([RoomTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Rooms_Status_IsActive] ON [Rooms] ([Status], [IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RoomTypes_Name] ON [RoomTypes] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261210081455_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261210081455_InitialCreate', N'10.0.16');
END;

COMMIT;
GO


-- ============================================================
-- Idempotent Sample Seed Data (Roles, RoomTypes, 12 Rooms)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'ADMIN')
BEGIN
    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (NEWID(), N'Admin', N'ADMIN', NEWID());
END;
GO

IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'GUEST')
BEGIN
    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (NEWID(), N'Guest', N'GUEST', NEWID());
END;
GO

IF NOT EXISTS (SELECT 1 FROM [RoomTypes])
BEGIN
    INSERT INTO [RoomTypes] ([Name], [Description], [CreatedAt])
    VALUES
        (N'Standard', N'Thoughtfully appointed rooms ideal for solo travelers and couples seeking comfort and value.', GETUTCDATE()),
        (N'Deluxe', N'Spacious rooms featuring upgraded furnishings, city or garden views, and premium bath amenities.', GETUTCDATE()),
        (N'Executive', N'Business-ready accommodations with dedicated workspace, lounge access, and panoramic views.', GETUTCDATE()),
        (N'Suite', N'Expansive luxury suites with separate living areas, curated decor, and bespoke hospitality.', GETUTCDATE());
END;
GO

IF NOT EXISTS (SELECT 1 FROM [Rooms])
BEGIN
    DECLARE @StandardId INT = (SELECT TOP 1 [Id] FROM [RoomTypes] WHERE [Name] = N'Standard');
    DECLARE @DeluxeId INT = (SELECT TOP 1 [Id] FROM [RoomTypes] WHERE [Name] = N'Deluxe');
    DECLARE @ExecutiveId INT = (SELECT TOP 1 [Id] FROM [RoomTypes] WHERE [Name] = N'Executive');
    DECLARE @SuiteId INT = (SELECT TOP 1 [Id] FROM [RoomTypes] WHERE [Name] = N'Suite');

    INSERT INTO [Rooms] ([RoomNumber], [Name], [RoomTypeId], [Description], [PricePerNight], [MaxOccupancy], [ImageUrl], [Amenities], [Status], [IsActive], [CreatedAt], [UpdatedAt])
    VALUES
        (N'101', N'Classic Courtyard Standard', @StandardId, N'A serene queen-bedded room overlooking the landscaped courtyard with warm lighting and crisp cotton linens.', 3500.00, 2, N'/images/rooms/standard-room.svg', N'Free Wi-Fi, Air Conditioning, 43-inch Smart TV, Tea/Coffee Maker, Rain Shower, Work Desk', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'102', N'Cozy Twin Standard', @StandardId, N'Comfortable twin-bedded accommodation tailored for friends or colleagues traveling together.', 3800.00, 2, N'/images/rooms/standard-room.svg', N'Free Wi-Fi, Air Conditioning, Twin Beds, 43-inch Smart TV, In-Room Safe, Daily Housekeeping', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'103', N'Garden Breeze Standard', @StandardId, N'Ground-floor retreat with direct access to the tranquil herb garden terrace and natural daylight.', 4200.00, 2, N'/images/rooms/standard-room.svg', N'Free Wi-Fi, Air Conditioning, Patio Access, Smart TV, Espresso Machine, Hair Dryer', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'201', N'Aurelia Deluxe King', @DeluxeId, N'Elegantly styled king room with plush seating alcove, marble bathroom, and skyline views.', 5500.00, 3, N'/images/rooms/deluxe-room.svg', N'Free Wi-Fi, King Bed, Balcony, Mini Bar, 50-inch Smart TV, Bathtub & Rain Shower, Breakfast Included', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'202', N'Horizon Deluxe Twin', @DeluxeId, N'Generous deluxe room with two plush queen beds, ideal for small families or extended stays.', 6000.00, 4, N'/images/rooms/deluxe-room.svg', N'Free Wi-Fi, Two Queen Beds, City View, Mini Fridge, Smart TV, Sofa Lounge, Room Service', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'203', N'Heritage Deluxe Veranda', @DeluxeId, N'Warm teak accents and a private furnished veranda overlooking the pool deck.', 6400.00, 3, N'/images/rooms/deluxe-room.svg', N'Free Wi-Fi, Private Veranda, King Bed, Pool View, Mini Bar, Bathrobes & Slippers, Breakfast Included', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'301', N'Executive Club King', @ExecutiveId, N'Designed for discerning business travelers with ergonomic workstation and evening club lounge privileges.', 8200.00, 2, N'/images/rooms/executive-room.svg', N'High-Speed Wi-Fi, Executive Lounge Access, Ergonomic Desk, Nespresso Machine, Ironing Press, Airport Transfer Discount', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'302', N'Skyline Executive Corner', @ExecutiveId, N'Dual-aspect corner room flooded with natural light and sweeping panoramic city vistas.', 8900.00, 3, N'/images/rooms/executive-room.svg', N'High-Speed Wi-Fi, Panoramic Windows, Lounge Access, 55-inch OLED TV, Soaking Tub, Late Checkout Priority', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'303', N'Diplomat Executive Room', @ExecutiveId, N'Quiet upper-floor sanctuary featuring soundproof glazing, private dining nook, and premium linens.', 9500.00, 3, N'/images/rooms/executive-room.svg', N'High-Speed Wi-Fi, Soundproofing, Lounge Access, Private Dining Nook, Smart Controls, Complimentary Pressing', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'401', N'Aurelia Junior Suite', @SuiteId, N'Open-plan luxury suite with sunken living area, bespoke artwork, and spa-inspired bathroom.', 12500.00, 4, N'/images/rooms/suite-room.svg', N'Free Wi-Fi, Separate Living Area, King Bed, Jacuzzi Tub, Butler Service, Complimentary Breakfast & High Tea', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'402', N'Royal Family Suite', @SuiteId, N'Two-zone family suite offering privacy for parents and a cozy lounge for children.', 15000.00, 5, N'/images/rooms/suite-room.svg', N'Free Wi-Fi, Two Sleeping Zones, Dining Table, Dual Smart TVs, Mini Kitchenette, Priority Concierge', 1, 1, GETUTCDATE(), GETUTCDATE()),
        (N'501', N'Presidential Penthouse Suite', @SuiteId, N'Our flagship top-floor residence with private terrace, formal dining room, and dedicated concierge.', 22000.00, 6, N'/images/rooms/suite-room.svg', N'Private Terrace, Formal Dining, Master King Bedroom, Spa Bath, 24/7 Butler, Complimentary Chauffeur Transfer', 1, 1, GETUTCDATE(), GETUTCDATE());
END;
GO

