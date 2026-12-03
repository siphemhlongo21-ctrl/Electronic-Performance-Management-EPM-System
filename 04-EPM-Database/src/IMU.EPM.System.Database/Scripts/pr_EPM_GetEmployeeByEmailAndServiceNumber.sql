IF OBJECT_ID('pr_EPM_GetEmployeeByEmailAndServiceNumber') IS NOT NULL
	BEGIN
		DROP PROCEDURE  pr_EPM_GetEmployeeByEmailAndServiceNumber;
	END
GO
CREATE PROCEDURE pr_EPM_GetEmployeeByEmailAndServiceNumber
	@Email VARCHAR(255),
	@ServiceNumber VARCHAR(10)
AS
	SELECT 
    [EmployeeNo] AS ServiceNumber, 
    [UserID] AS UserId, 
    [FirstName] AS FirstName, 
    [SecondName] AS SecondName, 
    [Surname] AS Surname, 
    [KnownAs] AS DisplayName, 
    [ISManager] AS IsManager, 
    [IsActive] AS IsActive, 
    [ManagerServiceNoOperational] AS ManagerServiceNumber, 
    [DeptDescription] AS Department, 
    [Designation] AS Designation, 
    [Post_grade] AS TaskGrade ,
    [Email] AS Email,
		[DateEngaged] AS DateEngaged
    FROM [dbo].[UST_EMPLOYEEDETAILSOPERATIONAL]
    WHERE [Email] = LTRIM(RTRIM(@Email)) COLLATE Latin1_General_CI_AS
		AND [EmployeeNo] = LTRIM(RTRIM(@ServiceNumber)) COLLATE Latin1_General_CI_AS
	AND IsActive = 'Y'