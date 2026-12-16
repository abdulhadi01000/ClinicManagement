CREATE PROCEDURE [dbo].[usp_Person_GetByNationalNo]
    @NationalNo NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1
        p.PersonID,
        p.FirstName,
        p.SecondName,
        p.LastName,
        p.NationalNo,
        p.CountryID,
        c.CountryName,
        p.BirthDate,
        p.Gender,
        p.Phone,
        p.Email,
        p.Address
    FROM Person p
    INNER JOIN Country c ON p.CountryID = c.CountryID
    WHERE p.NationalNo = @NationalNo;
END