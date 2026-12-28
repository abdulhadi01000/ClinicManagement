CREATE PROCEDURE [dbo].[usp_Patient_GetAll]
	@IsActive BIT = NULL,
    @PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT * 
	FROM uv_Patient vp 
	where (@IsActive IS NULL OR vp.PatientIsActive = @IsActive)
	ORDER BY vp.PatientID
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END