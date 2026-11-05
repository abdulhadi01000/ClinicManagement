CREATE PROCEDURE [dbo].[usp_Payment_Delete]
	@PaymentID int
AS
BEGIN
	SET NOCOUNT ON;

	DELETE Payment WHERE PaymentID = @PaymentID;
END