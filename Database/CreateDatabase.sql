CREATE DATABASE MilkVendorManagementDb;
GO
USE MilkVendorManagementDb;
GO

CREATE TABLE Tenants (
    TenantId INT IDENTITY PRIMARY KEY,
    VendorName NVARCHAR(150) NOT NULL,
    Mobile NVARCHAR(20) NOT NULL,
    Address NVARCHAR(300) NULL,
    GoldSalePrice DECIMAL(18,2) NOT NULL DEFAULT 100,
    CowSalePrice DECIMAL(18,2) NOT NULL DEFAULT 60,
    BuffaloSalePrice DECIMAL(18,2) NOT NULL DEFAULT 80,
    OtherSalePrice DECIMAL(18,2) NOT NULL DEFAULT 50,
    GoldPurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 90,
    CowPurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 55,
    BuffaloPurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 70,
    OtherPurchasePrice DECIMAL(18,2) NOT NULL DEFAULT 45,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL
);

CREATE TABLE Users (
    Id INT IDENTITY PRIMARY KEY,
    TenantId INT NOT NULL,
    MobileNumber NVARCHAR(20) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL,
    UserName NVARCHAR(256) NULL,
    NormalizedUserName NVARCHAR(256) NULL,
    Email NVARCHAR(256) NULL,
    NormalizedEmail NVARCHAR(256) NULL,
    EmailConfirmed BIT NOT NULL DEFAULT 0,
    PasswordHash NVARCHAR(MAX) NULL,
    SecurityStamp NVARCHAR(MAX) NULL,
    ConcurrencyStamp NVARCHAR(MAX) NULL,
    PhoneNumber NVARCHAR(MAX) NULL,
    PhoneNumberConfirmed BIT NOT NULL DEFAULT 0,
    TwoFactorEnabled BIT NOT NULL DEFAULT 0,
    LockoutEnd DATETIMEOFFSET NULL,
    LockoutEnabled BIT NOT NULL DEFAULT 0,
    AccessFailedCount INT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Users_Tenants FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);
CREATE UNIQUE INDEX IX_Users_MobileNumber ON Users(MobileNumber);

CREATE TABLE Customers (
    CustomerId INT IDENTITY PRIMARY KEY,
    TenantId INT NOT NULL,
    Name NVARCHAR(120) NOT NULL,
    Mobile NVARCHAR(20) NOT NULL,
    Address NVARCHAR(300) NULL,
    Gender NVARCHAR(20) NOT NULL,
    GoldSalePrice DECIMAL(18,2) NOT NULL,
    CowSalePrice DECIMAL(18,2) NOT NULL,
    BuffaloSalePrice DECIMAL(18,2) NOT NULL,
    OtherSalePrice DECIMAL(18,2) NOT NULL,
    GoldPurchasePrice DECIMAL(18,2) NOT NULL,
    CowPurchasePrice DECIMAL(18,2) NOT NULL,
    BuffaloPurchasePrice DECIMAL(18,2) NOT NULL,
    OtherPurchasePrice DECIMAL(18,2) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL
);
CREATE INDEX IX_Customers_TenantId ON Customers(TenantId);

CREATE TABLE Sales (
    SaleId INT IDENTITY PRIMARY KEY,
    TenantId INT NOT NULL,
    CustomerId INT NOT NULL,
    SaleDate DATE NOT NULL,
    Session INT NOT NULL,
    GoldQty DECIMAL(18,2) NOT NULL,
    CowQty DECIMAL(18,2) NOT NULL,
    BuffaloQty DECIMAL(18,2) NOT NULL,
    OtherQty DECIMAL(18,2) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_Sales_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);

CREATE TABLE Purchases (
    PurchaseId INT IDENTITY PRIMARY KEY,
    TenantId INT NOT NULL,
    PurchaseDate DATE NOT NULL,
    GoldQty DECIMAL(18,2) NOT NULL,
    CowQty DECIMAL(18,2) NOT NULL,
    BuffaloQty DECIMAL(18,2) NOT NULL,
    OtherQty DECIMAL(18,2) NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL
);

CREATE TABLE LedgerEntries (
    LedgerId INT IDENTITY PRIMARY KEY,
    TenantId INT NOT NULL,
    CustomerId INT NOT NULL,
    TransactionType INT NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    Notes NVARCHAR(500) NULL,
    EntryDate DATE NOT NULL,
    CreatedDate DATETIME2 NOT NULL,
    ModifiedDate DATETIME2 NULL,
    CONSTRAINT FK_LedgerEntries_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId)
);
GO
