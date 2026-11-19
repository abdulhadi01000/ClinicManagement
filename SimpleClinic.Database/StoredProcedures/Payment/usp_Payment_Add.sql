CREATE PROCEDURE [dbo].[usp_Payment_Add]
	@AppointmentID INT,
	@PaymentDate DATETIME,
	@PaymentMethodID INT,
	@AmountPaid MONEY,
	@Status INT,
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
	Status,
	Notes
	)
	VALUES
	(
	@AppointmentID,
	@PaymentDate,
	@PaymentMethodID,
	@AmountPaid,
	@Status,
	@Notes
	)
	SET @NewPaymentID = SCOPE_IDENTITY();
END