USE PetCare;
GO

IF OBJECT_ID(N'dbo.Owners', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Owners
    (
        OwnerId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Owners PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(40) NULL,
        Email NVARCHAR(150) NULL,
        Address NVARCHAR(200) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Veterinarians', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Veterinarians
    (
        VeterinarianId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Veterinarians PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Phone NVARCHAR(40) NULL,
        Email NVARCHAR(150) NULL,
        LicenseNumber NVARCHAR(60) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Pets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pets
    (
        PetId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Pets PRIMARY KEY,
        OwnerId INT NOT NULL,
        Name NVARCHAR(100) NOT NULL,
        Species NVARCHAR(60) NOT NULL,
        Breed NVARCHAR(80) NULL,
        BirthDate DATE NULL,
        CONSTRAINT FK_Pets_Owners FOREIGN KEY (OwnerId) REFERENCES dbo.Owners(OwnerId)
    );
END;
GO

IF OBJECT_ID(N'dbo.Consultations', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Consultations
    (
        ConsultationId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Consultations PRIMARY KEY,
        PetId INT NOT NULL,
        VeterinarianId INT NOT NULL,
        ConsultationDate DATETIME2(0) NOT NULL,
        Reason NVARCHAR(200) NOT NULL,
        Notes NVARCHAR(1000) NULL,
        CONSTRAINT FK_Consultations_Pets FOREIGN KEY (PetId) REFERENCES dbo.Pets(PetId),
        CONSTRAINT FK_Consultations_Veterinarians FOREIGN KEY (VeterinarianId) REFERENCES dbo.Veterinarians(VeterinarianId)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Owners)
    INSERT INTO dbo.Owners (FullName, Phone, Email, Address)
    VALUES (N'Ana Pérez', N'099 111 222', N'ana@example.com', N'Colonia del Sacramento');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Veterinarians)
    INSERT INTO dbo.Veterinarians (FullName, Phone, Email, LicenseNumber)
    VALUES (N'Dr. Martín Silva', N'099 333 444', N'msilva@example.com', N'VET-1001');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Pets)
BEGIN
    DECLARE @OwnerId INT = (SELECT TOP (1) OwnerId FROM dbo.Owners ORDER BY OwnerId);
    INSERT INTO dbo.Pets (OwnerId, Name, Species, Breed, BirthDate)
    VALUES (@OwnerId, N'Luna', N'Perro', N'Mestiza', '2021-05-10');
END;
GO