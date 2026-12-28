CREATE PROCEDURE [dbo].[usp_Person_ExistsByNationalNo]
	@NationalNo NVARCHAR(30),
	@ExcludePersonID INT = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF EXISTS (
	SELECT 1 FROM Person 
	WHERE NationalNo = @NationalNo 
	AND PersonID <> ISNULL(@ExcludePersonID, -1))
	SELECT CAST(1 AS BIT);
	
	ELSE
	SELECT CAST(0 AS BIT);
END