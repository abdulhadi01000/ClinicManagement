CREATE PROCEDURE [dbo].[usp_PaymentMethod_GetAll]
	@PageSize INT = 10,
    @Offset INT = 0
AS 
BEGIN
	SET NOCOUNT ON;
	
	SELECT
		PaymentMethodID,
		MethodName
	FROM PaymentMethod
	ORDER BY PaymentMethodID
	OFFSET @Offset ROWS
    FETCH NEXT @PageSize ROWS ONLY;

END