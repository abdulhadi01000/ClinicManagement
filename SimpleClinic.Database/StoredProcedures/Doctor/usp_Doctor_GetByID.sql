CREATE PROCEDURE [dbo].[usp_Doctor_GetByID]
	@DoctorID INT
AS
BEGIN

	SET NOCOUNT ON;

	SELECT TOP 1 
		d.DoctorID,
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
		d.IsActive,
		s.SpecializationID,
		s.SpecializationName

	FROM Doctor d 
	INNER JOIN Person p ON d.PersonID = p.PersonID 
	INNER JOIN Country c ON p.CountryID = c.CountryID
	INNER JOIN Specialization s on s.SpecializationID = d.SpecializationID

    WHERE d.DoctorID = @DoctorID;

END