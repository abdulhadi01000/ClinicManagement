CREATE PROCEDURE [dbo].[usp_Person_GetByID]
	@PersonID INT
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

	FROM Person p Join Country c
	on p.CountryID = c.CountryID
	WHERE p.PersonID = @PersonID;

END