IF OBJECT_ID(N'pr_EPM_GetEmployeesForNotifications') IS NOT NULL
	BEGIN
		DROP PROCEDURE pr_EPM_GetEmployeesForNotifications
	END
GO
CREATE PROCEDURE pr_EPM_GetEmployeesForNotifications
AS
	WITH Notificaiton_CTE(EmployeeNo
	, FirstName
	, Surname
	, ISManager
	, ManagerServiceNoOperational
	, Email
	, DateEngaged
	, Post_grade
	, Designation
	, UserID
	, GRADE
	, SecondName
	, KnownAs
	, DeptDescription
	, IsActive
	, RN
	)AS
(
	SELECT EmployeeNo
		, FirstName
		, Surname
		, ISManager
		, ManagerServiceNoOperational
		, Email
		, DateEngaged
		, Post_grade
		, Designation
		, UserID
		, LTRIM(RTRIM(SUBSTRING(Post_grade,2,2))) GRADE
		, SecondName
	  , KnownAs
	  , DeptDescription
		, IsActive
		, RN = ROW_NUMBER() OVER(PARTITION BY EmployeeNo ORDER BY DateEngaged)
	FROM [dbo].[UST_EMPLOYEEDETAILSOPERATIONAL]
	WHERE IsActive = 'Y'
		AND Email IS NOT NULL
		AND Post_grade LIKE 'T%'
		AND ISNUMERIC(SUBSTRING(Post_grade,2,2)) = 1
)

	SELECT EmployeeNo AS ServiceNumber
		, FirstName AS FirstName
		, Surname AS Surname
		, [ISManager] AS IsManager
		, ManagerServiceNoOperational AS ManagerServiceNumber
		, Email AS Email
		, DateEngaged AS DateEngaged
		, Post_grade AS TaskGrade
		, Designation AS Designation
		, UserID AS UserId
		, SecondName AS SecondName
		, KnownAs AS DisplayName
		, DeptDescription AS Department
		, IsActive AS IsActive
	FROM Notificaiton_CTE
	WHERE CAST(GRADE AS INT) >= 5 
	AND RN = 1
GO