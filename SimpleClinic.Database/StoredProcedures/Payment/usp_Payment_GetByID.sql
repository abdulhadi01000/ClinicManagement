CREATE PROCEDURE [dbo].[usp_Payment_GetByID]
	@PaymentID INT
AS
BEGIN
	SELECT TOP 1
	p.PaymentID,
	p.AppointmentID,
	p.PaymentDate,
	p.PaymentMethodID,
	p.AmountPaid,
	p.Notes,
	a.*

	FROM Payment p
	INNER JOIN uv_Appointment a on a.AppointmentID = p.AppointmentID
	WHERE PaymentID = @PaymentID

END