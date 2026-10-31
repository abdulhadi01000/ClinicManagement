CREATE PROCEDURE [dbo].[usp_Person_Delete]
	@PersonID int
AS
BEGIN
	Delete FROM Person 
	where PersonID = @PersonID
END