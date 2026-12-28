CREATE PROCEDURE [dbo].[usp_Person_Add]
    @FirstName VARCHAR(30),
    @SecondName VARCHAR(30),
    @LastName VARCHAR(30),
    @NationalNo VARCHAR(30),
    @CountryID INT,
    @BirthDate DATETIME,
    @Gender TINYINT,
    @Phone VARCHAR(30),
    @Email VARCHAR(50) = NULL,
    @Address NVARCHAR(150) = NULL,
    @NewPersonID INT OUTPUT
AS
BEGIN
    INSERT INTO Person
    (
    FirstName,
    SecondName,
    LastName,
    NationalNo,
    CountryID,
    BirthDate,
    Gender,
    Phone,
    Email,
    Address
    )
    VALUES 
    (
    @FirstName,
    @SecondName,
    @LastName,
    @NationalNo,
    @CountryID,
    @BirthDate,
    @Gender,
    @Phone,
    @Email,
    @Address
    )

    SET @NewPersonID = SCOPE_IDENTITY();
END