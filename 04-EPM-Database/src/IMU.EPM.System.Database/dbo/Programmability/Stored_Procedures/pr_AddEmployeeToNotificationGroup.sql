IF OBJECT_ID(N'pr_AddEmployeeToNotificationGroup') IS NOT NULL
	BEGIN
		DROP PROCEDURE pr_AddEmployeeToNotificationGroup
	END
GO
CREATE PROCEDURE pr_AddEmployeeToNotificationGroup
	@NotificationGroupType NotificationGroupType READONLY
AS
BEGIN
	BEGIN TRY
		BEGIN TRAN
			MERGE NotificationGroup AS target
			USING @NotificationGroupType AS source
			ON target.ServiceNumber = source.ServiceNumber
			WHEN NOT MATCHED BY target THEN
				INSERT (ServiceNumber, FirstName, Surname, IsManager, ManagerServiceNumber, Email, DateEngaged, TaskGrade, Designation, ActiveDirectoryUsername)
				VALUES(source.ServiceNumber, source.FirstName, source.Surname, source.IsManager, source.ManagerServiceNumber, source.Email, source.DateEngaged,source.TaskGrade, source.Designation, source.ActiveDirectoryUsername)
			WHEN MATCHED THEN
				UPDATE 
					SET ServiceNumber = source.ServiceNumber
					, FirstName = source.FirstName
					, Surname = source.Surname
					, IsManager = source.IsManager
					, ManagerServiceNumber = source.ManagerServiceNumber
					, Email = source.Email
					, DateEngaged = source.DateEngaged
					, TaskGrade = source.TaskGrade		
					, Designation = source.Designation
					, ActiveDirectoryUsername = source.ActiveDirectoryUsername
			WHEN NOT MATCHED BY source THEN
				DELETE;
		COMMIT TRAN
	END TRY
	BEGIN CATCH
		ROLLBACK
	END CATCH
END
GO