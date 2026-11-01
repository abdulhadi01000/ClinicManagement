CREATE PROCEDURE [dbo].[usp_Patient_GetAll]
    @PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT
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

	ORDER BY pa.PatientID

	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END