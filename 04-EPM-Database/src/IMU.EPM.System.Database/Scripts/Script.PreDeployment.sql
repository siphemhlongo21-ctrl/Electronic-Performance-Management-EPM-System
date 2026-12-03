/*
 Pre-Deployment Script Template							
--------------------------------------------------------------------------------------
 This file contains SQL statements that will be executed before the build script.	
 Use SQLCMD syntax to include a file in the pre-deployment script.			
 Example:      :r .\myfile.sql								
 Use SQLCMD syntax to reference a variable in the pre-deployment script.		
 Example:      :setvar TableName MyTable							
               SELECT * FROM [$(TableName)]					
--------------------------------------------------------------------------------------
*/

:r .\CreateDatabase.sql
:r ..\dbo\Tables\ReviewPeriod.sql
:r ..\dbo\Tables\ReviewStatus.sql
:r ..\dbo\Tables\Review.sql
:r ..\dbo\Tables\ReviewAudit.sql
:r ..\dbo\Triggers\ReviewAuditTrigger.sql
:r ..\dbo\Tables\ReviewKeyPerformanceArea.sql
:r ..\dbo\Tables\ReviewKeyPerformanceAreaAudit.sql
:r ..\dbo\Triggers\ReviewKeyPerformanceAreaAuditTrigger.sql
:r ..\dbo\Tables\ReviewIndicator.sql
:r ..\dbo\Tables\ReviewIndicatorAudit.sql
:r ..\dbo\Triggers\ReviewIndicatorAuditTrigger.sql
:r ..\dbo\Tables\ReviewObjective.sql 
:r ..\dbo\Tables\Competency.sql
:r ..\dbo\Tables\ReviewLearningPlan.sql
:r ..\dbo\Tables\CommentType.sql
:r ..\dbo\Tables\ReviewComment.sql
:r ..\dbo\Tables\ReviewFileType.sql
:r ..\dbo\Tables\ReviewFile.sql
:r ..\dbo\Tables\ReviewFileUploadLink.sql
:r ..\dbo\Tables\ReviewExceptionType.sql
:r ..\dbo\Tables\ReviewException.sql
:r ..\dbo\Tables\ReviewExceptionAudit.sql
:r ..\dbo\Triggers\ReviewExceptionAuditTrigger.sql
:r ..\dbo\Tables\ReviewLink.sql
:r ..\dbo\Tables\ReviewApproval.sql
:r ..\dbo\Tables\ReviewDelegationType.sql
:r ..\dbo\Tables\ReviewDelegation.sql
:r ..\dbo\Tables\ReviewDelegationAudit.sql
:r ..\dbo\Triggers\ReviewDelegationAuditTrigger.sql
:r ..\dbo\Tables\EpmUser.sql
:r ..\dbo\Tables\EpmUserPasswordHistory.sql
:r ..\dbo\Tables\EpmRole.sql
:r ..\dbo\Tables\EpmUserRole.sql
:r ..\dbo\Tables\NotificationState.sql
:r ..\dbo\Tables\ProcessType.sql
:r ..\dbo\Tables\CompletedProcess.sql
:r ..\dbo\Tables\NotificationGroup.sql
:r ..\dbo\Tables\NewCommerNotification.sql
:r ..\dbo\Tables\PlanApprovalStage.sql
:r ..\dbo\Tables\PlanApprovalFile.sql
:r ..\dbo\Tables\PlanApprovalFileAudit.sql
:r ..\dbo\Tables\Schedule.sql
:r ..\dbo\Programmability\Types\PlanTranfer.Type.sql
:r ..\dbo\Programmability\Types\NotificationGroup.Type.sql


