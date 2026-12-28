CREATE PROCEDURE [dbo].[usp_Specialization_GetAll] 
AS 
BEGIN
	SET NOCOUNT ON;
	
	SELECT
		SpecializationID,
		SpecializationName
	FROM Specialization s
	ORDER BY s.SpecializationID;

END