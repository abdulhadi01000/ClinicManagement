CREATE PROCEDURE [dbo].[usp_Payment_UpdateStatus]
    @PaymentID INT,
    @Status INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Payment
    SET Status = @Status
    WHERE PaymentID = @PaymentID;
END