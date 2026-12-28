CREATE PROCEDURE [dbo].[usp_PaymentMethod_GetByID]
	@PaymentMethodID INT
AS 
BEGIN
	SET NOCOUNT ON;

	SELECT TOP 1
		PaymentMethodID,
		MethodName
	FROM PaymentMethod
	WHERE PaymentMethodID = @PaymentMethodID;

END