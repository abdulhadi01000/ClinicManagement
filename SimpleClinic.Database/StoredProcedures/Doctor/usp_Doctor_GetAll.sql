CREATE PROCEDURE [dbo].[usp_Doctor_GetAll]
	@IsActive BIT = NULL,
    @PageSize INT = 10,
    @Offset INT = 0
AS
BEGIN
    SET NOCOUNT ON;

	SELECT * 
	FROM uv_Doctor vd
	WHERE (@IsActive IS NULL OR vd.DoctorIsActive = @IsActive)
	ORDER BY vd.DoctorID
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END