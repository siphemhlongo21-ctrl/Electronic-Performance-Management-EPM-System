/*
Post-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be appended to the build script.		
 Use SQLCMD syntax to include a file in the post-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the post-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/
:r .\NotificationState.Data.sql
:r .\ProcessType.Data.sql
:r .\CommentType.Data.sql
:r .\ReviewStatus.Data.sql
:r .\ReviewFileType.Data.sql
:r .\ReviewExceptionType.Data.sql
:r .\ReviewDelegationType.Data.sql
:r .\PlanApprovalStage.Data.sql
:r .\EpmRole.Data.sql

:r ..\dbo\Programmability\Stored_Procedures\pr_ClonePlan.sql
:r ..\dbo\Programmability\Stored_Procedures\pr_TransferPlan.sql
:r ..\dbo\Programmability\Stored_Procedures\pr_AddEmployeeToNotificationGroup.sql

:r ..\dbo\Triggers\PlanApprovalFileAudit_Trigger.sql
:r ..\dbo\Triggers\ReviewAuditTrigger.sql
:r ..\dbo\Triggers\ReviewDelegationAuditTrigger.sql
:r ..\dbo\Triggers\ReviewExceptionAuditTrigger.sql
:r ..\dbo\Triggers\ReviewIndicatorAuditTrigger.sql
:r ..\dbo\Triggers\ReviewKeyPerformanceAreaAuditTrigger.sql
:r .\Increase_ManagerComment_Column_Size.sql