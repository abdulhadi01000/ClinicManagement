CREATE PROCEDURE [dbo].[usp_Payment_GetAll]
	@PageSize INT = 10,
	@Offset INT = 0
AS
BEGIN
	SELECT
	p.PaymentID,
	p.AppointmentID,
	p.PaymentDate,
	p.PaymentMethodID,
	p.AmountPaid,
	p.Notes,
	a.*

	FROM Payment p
	INNER JOIN uv_Appointment a on a.AppointmentID = p.AppointmentID
	ORDER BY P.PaymentID
	OFFSET @Offset ROWS
	FETCH NEXT @PageSize ROWS ONLY;

END