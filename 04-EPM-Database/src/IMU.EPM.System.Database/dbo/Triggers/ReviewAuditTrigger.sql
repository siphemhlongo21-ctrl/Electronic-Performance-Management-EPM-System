IF OBJECT_ID(N'ReviewAudit_Trigger') IS NOT NULL
	BEGIN
		DROP TRIGGER ReviewAudit_Trigger
	END
GO

CREATE TRIGGER ReviewAudit_Trigger ON dbo.Review	AFTER INSERT, UPDATE, DELETE 
	NOT FOR REPLICATION
AS
	BEGIN
		SET NOCOUNT ON
		DECLARE @Activity VARCHAR(6);
		IF UPDATE(ServiceNumber) OR UPDATE(ManagerServiceNumber) OR UPDATE(ModeratorServiceNumber)
			BEGIN				
				IF EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'UPDATE';
						INSERT INTO ReviewAudit
							( ReviewId
								,ReviewPeriodId
								,ServiceNumber
								,ManagerServiceNumber
								,ModeratorServiceNumber
								,ReviewStatusId
								,IsLocked
								,DateCreated
								,AddedByServiceNumber
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewId
								,i.ReviewPeriodId
								,i.ServiceNumber
								,i.ManagerServiceNumber
								,i.ModeratorServiceNumber
								,i.ReviewStatusId
								,i.IsLocked
								,i.DateCreated
								,i.AddedByServiceNumber
								, GETDATE()
								, @Activity
						FROM inserted i
					END
					IF EXISTS(SELECT * FROM inserted) AND NOT EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'INSERT';
						INSERT INTO ReviewAudit
							( ReviewId
								,ReviewPeriodId
								,ServiceNumber
								,ManagerServiceNumber
								,ModeratorServiceNumber
								,ReviewStatusId
								,IsLocked
								,DateCreated
								,AddedByServiceNumber
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewId
								,i.ReviewPeriodId
								,i.ServiceNumber
								,i.ManagerServiceNumber
								,i.ModeratorServiceNumber
								,i.ReviewStatusId
								,i.IsLocked
								,i.DateCreated
								,i.AddedByServiceNumber
								, GETDATE()
								, @Activity
						FROM inserted i
					END					
			END
		IF NOT EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
				BEGIN
					SET @Activity = 'DELETE';
					INSERT INTO ReviewAudit
							( ReviewId
								,ReviewPeriodId
								,ServiceNumber
								,ManagerServiceNumber
								,ModeratorServiceNumber
								,ReviewStatusId
								,IsLocked
								,DateCreated
								,AddedByServiceNumber
								,AuditDate
								,Activity
							)
					SELECT
							d.ReviewId
								,d.ReviewPeriodId
								,d.ServiceNumber
								,d.ManagerServiceNumber
								,d.ModeratorServiceNumber
								,d.ReviewStatusId
								,d.IsLocked
								,d.DateCreated
								,d.AddedByServiceNumber
								, GETDATE()
								, @Activity
					FROM deleted d
				END
	END
	GO
ALTER TABLE [dbo].[Review] ENABLE TRIGGER [ReviewAudit_Trigger]
GO