CREATE PROCEDURE [dbo].[usp_Specialization_GetAll]
	@PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT
		SpecializationID,
		SpecializationName

	FROM Specialization s
	
	ORDER BY s.SpecializationID
	
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;
END