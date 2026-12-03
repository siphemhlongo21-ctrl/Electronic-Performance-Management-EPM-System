IF OBJECT_ID('pr_EPM_GetEmployeeByActiveDirectoryUsername') IS NOT NULL
	BEGIN
		DROP PROCEDURE  pr_EPM_GetEmployeeByActiveDirectoryUsername;
	END
GO
CREATE PROCEDURE pr_EPM_GetEmployeeByActiveDirectoryUsername
	@UserId VARCHAR(255)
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
    WHERE [UserID] = LTRIM(RTRIM(@UserId)) COLLATE Latin1_General_CI_AS
	AND IsActive = 'Y'