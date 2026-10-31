CREATE PROCEDURE [dbo].[usp_Person_Update]
	@PersonID INT,
    @FirstName VARCHAR(30),
    @SecondName VARCHAR(30),
    @LastName VARCHAR(30),
    @NationalNo VARCHAR(30),
    @CountryID INT,
    @BirthDate DATETIME,
    @Gender TINYINT,
    @Phone VARCHAR(30),
    @Email VARCHAR(50),
    @Address NVARCHAR(150)
AS
BEGIN

SET NOCOUNT ON;

UPDATE Person SET
    FirstName = @FirstName,
    SecondName = @SecondName,
    LastName = @LastName,
    NationalNo = @NationalNo,
    CountryID = @CountryID,
    BirthDate = @BirthDate,
    Gender = @Gender,
    Phone = @Phone,
    Email = @Email,
    Address = @Address

    WHERE PersonID = @PersonID

END