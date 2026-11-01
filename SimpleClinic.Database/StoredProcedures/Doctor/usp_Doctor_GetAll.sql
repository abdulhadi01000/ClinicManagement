CREATE PROCEDURE [dbo].[usp_Doctor_GetAll]
	@IsActive BIT = NULL,
    @PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT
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
	WHERE d.IsActive = @IsActive
	ORDER BY d.DoctorID

	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END