CREATE PROCEDURE [dbo].[usp_Payment_Update]
	@PaymentID INT,
	@AppointmentID INT,
	@PaymentDate DATETIME,
	@PaymentMethodID INT,
	@AmountPaid MONEY,
	@Status INT,
	@Notes NVARCHAR(200)
AS
BEGIN

	SET NOCOUNT ON;

	UPDATE Payment SET
	AppointmentID	= @AppointmentID,
	PaymentDate		= @PaymentDate,
	PaymentMethodID = @PaymentMethodID,
	AmountPaid 		= @AmountPaid,
	Status			= @Status,
	Notes 			= @Notes

	WHERE PaymentID = @PaymentID 

END