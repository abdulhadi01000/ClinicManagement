CREATE PROCEDURE [dbo].[usp_Specialization_GetByID]
	@SpecializationID INT
AS
BEGIN
	SET NOCOUNT ON;

	SELECT
		SpecializationID,
		SpecializationName
	FROM Specialization
	
	WHERE SpecializationID = @SpecializationID
END