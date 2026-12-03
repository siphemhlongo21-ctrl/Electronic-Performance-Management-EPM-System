IF OBJECT_ID(N'ReviewExceptionAudit_Trigger') IS NOT NULL
	BEGIN
		DROP TRIGGER ReviewExceptionAudit_Trigger
	END
GO

CREATE TRIGGER ReviewExceptionAudit_Trigger ON dbo.ReviewException	AFTER INSERT, UPDATE, DELETE 
	NOT FOR REPLICATION
AS
	BEGIN
		SET NOCOUNT ON
		DECLARE @Activity VARCHAR(6);
		IF UPDATE(ExceptionServiceNumber) OR UPDATE(ExceptionStartDate) OR UPDATE(ExceptionEndDate) OR UPDATE(ReviewPeriodId) OR UPDATE(IsDeleted)
			BEGIN				
				IF EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'UPDATE';
						INSERT INTO ReviewExceptionAudit
							( ReviewExceptionId
								,ExceptionServiceNumber
								,AddedByServiceNumber
								,DateAdded
								,ExceptionStartDate
								,ExceptionEndDate
								,ReviewPeriodId
								,ReviewExceptionTypeId
								,IsDeleted
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewExceptionId
								,i.ExceptionServiceNumber
								,i.AddedByServiceNumber
								,i.DateAdded
								,i.ExceptionStartDate
								,i.ExceptionEndDate
								,i.ReviewPeriodId
								,i.ReviewExceptionTypeId
								,i.IsDeleted
								, GETDATE()
								, @Activity
						FROM inserted i
					END
					IF EXISTS(SELECT * FROM inserted) AND NOT EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'INSERT';
						INSERT INTO ReviewExceptionAudit
							( ReviewExceptionId
								,ExceptionServiceNumber
								,AddedByServiceNumber
								,DateAdded
								,ExceptionStartDate
								,ExceptionEndDate
								,ReviewPeriodId
								,ReviewExceptionTypeId
								,IsDeleted
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewExceptionId
								,i.ExceptionServiceNumber
								,i.AddedByServiceNumber
								,i.DateAdded
								,i.ExceptionStartDate
								,i.ExceptionEndDate
								,i.ReviewPeriodId
								,i.ReviewExceptionTypeId
								,i.IsDeleted
								, GETDATE()
								, @Activity
						FROM inserted i
					END					
			END
		IF NOT EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
				BEGIN
					SET @Activity = 'DELETE';
					INSERT INTO ReviewExceptionAudit
							( ReviewExceptionId
								,ExceptionServiceNumber
								,AddedByServiceNumber
								,DateAdded
								,ExceptionStartDate
								,ExceptionEndDate
								,ReviewPeriodId
								,ReviewExceptionTypeId
								,IsDeleted
								,AuditDate
								,Activity
							)
					SELECT
							d.ReviewExceptionId
								,d.ExceptionServiceNumber
								,d.AddedByServiceNumber
								,d.DateAdded
								,d.ExceptionStartDate
								,d.ExceptionEndDate
								,d.ReviewPeriodId
								,d.ReviewExceptionTypeId
								,d.IsDeleted
								, GETDATE()
								, @Activity
					FROM deleted d
				END
	END
	GO
ALTER TABLE [dbo].[ReviewException] ENABLE TRIGGER [ReviewExceptionAudit_Trigger]
GO