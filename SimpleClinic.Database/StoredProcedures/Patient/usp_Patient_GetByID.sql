CREATE PROCEDURE [dbo].[usp_Patient_GetByID]
	@PatientID INT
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
		p.Address,
		pa.PatientID,
		pa.IsActive

	FROM Patient pa 
    INNER JOIN Person p ON pa.PersonID = p.PersonID 
    INNER JOIN Country c ON p.CountryID = c.CountryID
    WHERE pa.PatientID = @PatientID;
END