CREATE PROCEDURE [dbo].[usp_Payment_GetAll]
	@PageSize INT = 10,
	@Offset INT = 0
AS
BEGIN
	SET NOCOUNT ON;
	
	SELECT *
	FROM uv_Payment P
	ORDER BY P.PaymentID DESC
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END