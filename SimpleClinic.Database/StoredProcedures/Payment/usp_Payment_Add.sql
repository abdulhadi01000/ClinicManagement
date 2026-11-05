CREATE PROCEDURE [dbo].[usp_Payment_Add]
	@AppointmentID INT,
	@PaymentDate DATETIME,
	@PaymentMethodID INT,
	@AmountPaid MONEY,
	@Notes NVARCHAR(200),
	@NewPaymentID INT OUTPUT

AS
BEGIN

	INSERT INTO Payment 
	(
	AppointmentID,
	PaymentDate,
	PaymentMethodID,
	AmountPaid,
	Notes
	)
	VALUES
	(
	@AppointmentID,
	@PaymentDate,
	@PaymentMethodID,
	@AmountPaid,
	@Notes
	)
	SET @NewPaymentID = SCOPE_IDENTITY();
END