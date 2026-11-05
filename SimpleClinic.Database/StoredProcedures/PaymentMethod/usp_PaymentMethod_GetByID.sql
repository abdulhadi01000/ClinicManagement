CREATE PROCEDURE [dbo].[usp_PaymentMethod_GetByID]
	@PaymentMethodID INT
AS 
BEGIN
	SET NOCOUNT ON;

	SELECT
		PaymentMethodID,
		MethodName
	FROM PaymentMethod
	WHERE PaymentMethodID = @PaymentMethodID;

END