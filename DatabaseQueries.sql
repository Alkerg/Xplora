-- BASES DE DATOS

CREATE TABLE dbo.Categories
(
    Id    INT IDENTITY(100,1) NOT NULL,
    Name  NVARCHAR(100)     NOT NULL,

    CONSTRAINT PK_Categories      PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Categories_Name UNIQUE (Name)
);

CREATE TABLE dbo.Brands
(
    Id    INT IDENTITY(1,1) NOT NULL,
    Name  NVARCHAR(100)     NOT NULL,

    CONSTRAINT PK_Brands      PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Brands_Name UNIQUE (Name)
);

CREATE TABLE dbo.Products
(
    Id           INT IDENTITY(1,1) NOT NULL,
    Name         NVARCHAR(150)     NOT NULL,
    Description  NVARCHAR(1000)    NOT NULL CONSTRAINT DF_Products_Description DEFAULT (N''),
    Slug         NVARCHAR(160)     NOT NULL,
    ImageUrl     NVARCHAR(500)     NULL,
    Price        DECIMAL(18,2)     NOT NULL,
    Stock        INT               NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0),
    CategoryId   INT               NOT NULL,
    BrandId      INT               NULL,
    CreatedAt    DATETIME2(3)      NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt    DATETIME2(3)      NULL,

    CONSTRAINT PK_Products            PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Products_Slug       UNIQUE (Slug),
    CONSTRAINT CK_Products_Price      CHECK (Price > 0),
    CONSTRAINT CK_Products_Stock      CHECK (Stock >= 0),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (Id),
    CONSTRAINT FK_Products_Brands     FOREIGN KEY (BrandId)    REFERENCES dbo.Brands (Id) ON DELETE SET NULL
);

CREATE TABLE dbo.Users
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Email        NVARCHAR(256)     NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash NVARCHAR(500)     NOT NULL,
    Role         NVARCHAR(20)      NOT NULL CONSTRAINT DF_Users_Role DEFAULT (N'Usuario')
                                            CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'Usuario')),
    CreatedAt    DATETIME2(0)      NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSUTCDATETIME())
);
GO

CREATE INDEX IX_Products_CategoryId ON dbo.Products (CategoryId);
CREATE INDEX IX_Products_BrandId    ON dbo.Products (BrandId);







-- PROCEDIMIENTOS ALMACENADOS

CREATE OR ALTER PROCEDURE dbo.GetCategories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name
    FROM dbo.Categories
    ORDER BY Name;
END
GO



CREATE OR ALTER PROCEDURE dbo.GetCategoryById
@Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name
    FROM dbo.Categories
    WHERE Id = @Id;
END
GO    



CREATE OR ALTER PROCEDURE dbo.CreateCategory
@Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Name = LTRIM(RTRIM(@Name));

    IF @Name IS NULL OR @Name = N''
       OR EXISTS (SELECT 1 FROM dbo.Categories WHERE Name = @Name)
    BEGIN
        SELECT 0 AS Id;
        RETURN;
    END

    INSERT INTO dbo.Categories (Name)
    VALUES (@Name);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO


CREATE OR ALTER PROCEDURE dbo.DeleteCategory
@Id INT
AS
BEGIN
    DECLARE @Rows INT = 0;

    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE CategoryId = @Id)
    BEGIN
        DELETE FROM dbo.Categories
        WHERE Id = @Id;

        SET @Rows = @@ROWCOUNT;
    END

    SELECT @Rows AS RowsAffected;
END
GO



CREATE OR ALTER PROCEDURE dbo.GetBrands
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name
    FROM dbo.Brands
    ORDER BY Name;
END
GO


CREATE OR ALTER PROCEDURE dbo.GetBrandById
@Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name
    FROM dbo.Brands
    WHERE Id = @Id;
END
GO




CREATE OR ALTER PROCEDURE dbo.CreateBrand
@Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Name = LTRIM(RTRIM(@Name));

    IF @Name IS NULL OR @Name = N''
       OR EXISTS (SELECT 1 FROM dbo.Brands WHERE Name = @Name)
    BEGIN
        SELECT 0 AS Id;
        RETURN;
    END

    INSERT INTO dbo.Brands (Name)
    VALUES (@Name);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO




CREATE OR ALTER PROCEDURE dbo.UpdateBrand
@Id INT,
@Name NVARCHAR(100)
AS	
BEGIN
    SET NOCOUNT ON;

    SET @Name = LTRIM(RTRIM(@Name));

    IF @Name IS NULL OR @Name = N''
       OR EXISTS (SELECT 1 FROM dbo.Brands WHERE Name = @Name AND Id <> @Id)
    BEGIN
        SELECT 0 AS RowsAffected;
        RETURN;
    END

    UPDATE dbo.Brands
    SET Name = @Name
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO




CREATE OR ALTER PROCEDURE dbo.CreateProduct
@Name NVARCHAR(150),
@Description NVARCHAR(1000) = N'',
@ImageUrl    NVARCHAR(500)  = NULL,
@Price       DECIMAL(18,2),
@Stock       INT,
@CategoryId  INT,
@BrandId     INT            = NULL,
@Slug        NVARCHAR(160)
AS
BEGIN
    SET NOCOUNT ON;

    SET @BrandId     = NULLIF(@BrandId, 0);

    IF @Name IS NULL OR @Name = N''
       OR @Price IS NULL OR @Price <= 0
       OR @Stock IS NULL OR @Stock < 0
       OR NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Id = @CategoryId)
       OR (@BrandId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE Id = @BrandId))
    BEGIN
        SELECT -1 AS Id;
        RETURN;
    END

    INSERT INTO dbo.Products
        (Name, Description, Slug, ImageUrl, Price, Stock, CategoryId, BrandId, CreatedAt, UpdatedAt)
    VALUES
        (@Name, @Description, @Slug, @ImageUrl, @Price, @Stock, @CategoryId, @BrandId, SYSUTCDATETIME(), SYSUTCDATETIME());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO


EXEC dbo.CreateCategory @Name = N'Smartphones';
EXEC dbo.CreateCategory @Name = N'Laptops';
EXEC dbo.CreateCategory @Name = N'Audio';
EXEC dbo.CreateCategory @Name = N'Televisores';
EXEC dbo.CreateCategory @Name = N'Accesorios';


EXEC dbo.CreateBrand @Name = N'Samsung';
EXEC dbo.CreateBrand @Name = N'Apple';
EXEC dbo.CreateBrand @Name = N'Sony';
EXEC dbo.CreateBrand @Name = N'Lenovo';
EXEC dbo.CreateBrand @Name = N'Logitech';

GO

CREATE OR ALTER PROCEDURE dbo.GetProductById
@Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Name, p.Description, p.Slug, p.ImageUrl, p.Price, p.Stock, p.CategoryId, c.Name AS CategoryName, p.BrandId,
           b.Name AS BrandName, p.CreatedAt, p.UpdatedAt
    FROM dbo.Products AS p
    INNER JOIN dbo.Categories AS c ON c.Id = p.CategoryId
    LEFT  JOIN dbo.Brands     AS b ON b.Id = p.BrandId
    WHERE p.Id = @Id;
END
GO



CREATE OR ALTER PROCEDURE dbo.DeleteProduct
@Id INT
AS
BEGIN
    DECLARE @Rows INT;

    DELETE FROM dbo.Products
    WHERE Id = @Id;

    SET @Rows = @@ROWCOUNT;

    SELECT @Rows AS RowsAffected;
END
GO


CREATE OR ALTER PROCEDURE dbo.GetProductBySlug
@Slug NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Name, p.Description, p.Slug, p.ImageUrl, p.Price, p.Stock, p.CategoryId, c.Name AS CategoryName,
           p.BrandId, b.Name AS BrandName, p.CreatedAt, p.UpdatedAt
    FROM dbo.Products AS p
    INNER JOIN dbo.Categories AS c ON c.Id = p.CategoryId
    LEFT  JOIN dbo.Brands     AS b ON b.Id = p.BrandId
    WHERE p.Slug = @Slug;
END
GO





CREATE OR ALTER PROCEDURE dbo.UpdateBrand
@Id   INT,
@Name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Name IS NULL OR @Name = N''
       OR EXISTS (SELECT 1 FROM dbo.Brands WHERE Name = @Name AND Id <> @Id)
    BEGIN
        SELECT 0 AS RowsAffected;
        RETURN;
    END

    UPDATE dbo.Brands
    SET Name = @Name
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO




CREATE OR ALTER PROCEDURE dbo.GetUserByEmail
@Email NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Email, PasswordHash, Role
    FROM dbo.Users
    WHERE Email = @Email;
END
GO



CREATE OR ALTER PROCEDURE dbo.CreateUser
@Email        NVARCHAR(256),
@PasswordHash NVARCHAR(500),
@Role         NVARCHAR(20) = N'Usuario'
AS
BEGIN
    SET NOCOUNT ON;

    IF @Email IS NULL OR @Email = N''
       OR @PasswordHash IS NULL OR @PasswordHash = N''
       OR @Role NOT IN (N'Admin', N'Usuario')
       OR EXISTS (SELECT 1 FROM dbo.Users WHERE Email = @Email)
    BEGIN
        SELECT 0 AS Id;
        RETURN;
    END

    INSERT INTO dbo.Users (Email, PasswordHash, Role)
    VALUES (@Email, @PasswordHash, @Role);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END
GO


CREATE OR ALTER PROCEDURE dbo.UpdateProduct
@Id          INT,
@Name        NVARCHAR(150),
@Description NVARCHAR(2000) = N'',
@ImageUrl    NVARCHAR(500)  = NULL,
@Price       DECIMAL(18,2),
@Stock       INT,
@CategoryId  INT,
@BrandId     INT            = NULL,
@Slug        NVARCHAR(200)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SET @BrandId     = NULLIF(@BrandId, 0);

    IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE Id = @Id)
       OR @Name IS NULL OR @Name = N''
       OR @Price IS NULL OR @Price <= 0
       OR @Stock IS NULL OR @Stock < 0
       OR NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE Id = @CategoryId)
       OR (@BrandId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Brands WHERE Id = @BrandId))
    BEGIN
        SELECT 0 AS RowsAffected;
        RETURN;
    END

    UPDATE dbo.Products
    SET Name        = @Name,
        Description = @Description,
        Slug        = @Slug,
        ImageUrl    = @ImageUrl,
        Price       = @Price,
        Stock       = @Stock,
        CategoryId  = @CategoryId,
        BrandId     = @BrandId,
        UpdatedAt   = SYSUTCDATETIME()
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO



UPDATE dbo.Products
SET ImageUrl  = N'https://placehold.co/200x200',
    UpdatedAt = SYSUTCDATETIME()
WHERE Id = 4;
GO



CREATE OR ALTER PROCEDURE dbo.GetProducts
@CategoryIds NVARCHAR(MAX)  = NULL,
@MinPrice    DECIMAL(18,2)  = NULL,
@MaxPrice    DECIMAL(18,2)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.Id, p.Name, p.Description, p.Slug, p.ImageUrl, p.Price, p.Stock,
        p.CategoryId, c.Name AS CategoryName, p.BrandId, b.Name AS BrandName,
        p.CreatedAt, p.UpdatedAt
    FROM dbo.Products AS p
    INNER JOIN dbo.Categories AS c ON c.Id = p.CategoryId
    LEFT  JOIN dbo.Brands     AS b ON b.Id = p.BrandId
    WHERE (@CategoryIds IS NULL
        OR p.CategoryId IN (SELECT TRY_CAST(value AS INT) FROM STRING_SPLIT(@CategoryIds, ',')))
    AND (@MinPrice IS NULL OR p.Price >= @MinPrice)
    AND (@MaxPrice IS NULL OR p.Price <= @MaxPrice)
    ORDER BY p.Id
END