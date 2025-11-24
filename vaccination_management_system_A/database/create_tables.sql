
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Role NVARCHAR(20) NOT NULL -- e.g. 'Admin' or 'Operator'
);

CREATE TABLE PersonalInf (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    NationalId NVARCHAR(20) NOT NULL UNIQUE,
    BirthDate NVARCHAR(20) NULL
);

CREATE TABLE Vaccine (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Company NVARCHAR(100) NULL,
    ExpiryDate NVARCHAR(20) NULL
);

CREATE TABLE VacDone (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CitizenId INT NOT NULL,
    VaccineId INT NOT NULL,
    Dose NVARCHAR(20) NOT NULL,
    VaccinationDate NVARCHAR(20) NOT NULL,
    FOREIGN KEY (CitizenId) REFERENCES PersonalInf(Id),
    FOREIGN KEY (VaccineId) REFERENCES Vaccine(Id)
);

INSERT INTO Users (Username, Password, Role)
VALUES ('admin', 'admin123', 'Admin');
