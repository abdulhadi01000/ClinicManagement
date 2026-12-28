CREATE TABLE Person (
    PersonID INT IDENTITY(1, 1) PRIMARY KEY,
    FirstName VARCHAR(30) NOT NULL,
    SecondName VARCHAR(30) NOT NULL,
    LastName VARCHAR(30) NOT NULL,
    NationalNo VARCHAR(30) NOT NULL UNIQUE,
    CountryID INT NOT NULL,
    BirthDate DATETIME NOT NULL,
    Gender TINYINT NOT NULL, -- 1: Male, 2: Female
    Phone VARCHAR(30) NOT NULL,
    Email VARCHAR(50) NULL,
    Address NVARCHAR(150) NULL,
    CONSTRAINT FK_Person_Countries FOREIGN KEY (CountryID) REFERENCES Country(CountryID)
);