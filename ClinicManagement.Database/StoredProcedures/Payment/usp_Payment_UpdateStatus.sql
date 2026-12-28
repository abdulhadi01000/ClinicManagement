CREATE PROCEDURE [dbo].[usp_Payment_UpdateStatus]
    @PaymentID INT,
    @Status INT
AS
BEGIN
    UPDATE dbo.Payment
    SET Status = @Status
    WHERE PaymentID = @PaymentID;
END