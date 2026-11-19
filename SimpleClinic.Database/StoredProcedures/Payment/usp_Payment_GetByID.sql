CREATE PROCEDURE [dbo].[usp_Payment_GetByID]
	@PaymentID INT
AS
BEGIN
	SET NOCOUNT ON;
	SELECT TOP 1 * 
	FROM uv_Payment
	WHERE PaymentID = @PaymentID

END