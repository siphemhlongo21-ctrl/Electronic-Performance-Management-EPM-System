IF OBJECT_ID(N'pr_EPM_GetEmployeeByFullname') IS NOT NULL
	BEGIN
		DROP PROCEDURE pr_EPM_GetEmployeeByFullname
	END
GO
CREATE PROCEDURE pr_EPM_GetEmployeeByFullname 
	@firstname VARCHAR(40) = NULL,
	@surname VARCHAR(50) = NULL
AS
	IF @firstname IS NOT NULL AND @surname IS NOT NULL
	BEGIN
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
			WHERE IsActive = 'Y'
			AND [FirstName] LIKE LTRIM(RTRIM(@firstname)) + '%' COLLATE LATIN1_GENERAL_CI_AS
			AND [Surname] LIKE LTRIM(RTRIM(@surname)) +'%' COLLATE LATIN1_GENERAL_CI_AS	
	END
	ELSE IF @firstname IS NOT NULL
	BEGIN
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
			WHERE IsActive = 'Y'
		AND [FirstName] LIKE LTRIM(RTRIM(@firstname)) + '%' COLLATE LATIN1_GENERAL_CI_AS
	END
	ELSE IF @surname IS NOT NULL
	BEGIN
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
			WHERE IsActive = 'Y'
		AND [Surname] LIKE LTRIM(RTRIM(@surname)) +'%' COLLATE LATIN1_GENERAL_CI_AS	
	END

	