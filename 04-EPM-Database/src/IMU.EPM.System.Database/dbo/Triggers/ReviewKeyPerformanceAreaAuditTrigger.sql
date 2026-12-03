IF OBJECT_ID(N'ReviewKeyPerformanceAreaAudit_Trigger') IS NOT NULL
	BEGIN
		DROP TRIGGER ReviewKeyPerformanceAreaAudit_Trigger
	END
GO

CREATE TRIGGER ReviewKeyPerformanceAreaAudit_Trigger ON dbo.ReviewKeyPerformanceArea	AFTER INSERT, UPDATE, DELETE 
	NOT FOR REPLICATION
AS
	BEGIN
		SET NOCOUNT ON
		DECLARE @Activity VARCHAR(6);
		IF UPDATE(KeyPerformanceArea) OR UPDATE(ManagerComment) OR UPDATE(ModeratorComment)
			BEGIN				
				IF EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'UPDATE';
						INSERT INTO ReviewKeyPerformanceAreaAudit
							( ReviewKeyPerformanceAreaId
								,ReviewId
								,KeyPerformanceArea
								,ManagerComment
								,ModeratorComment
								,AddedByServiceNumber
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewKeyPerformanceAreaId
								,i.ReviewId
								,i.KeyPerformanceArea
								,i.ManagerComment
								,i.ModeratorComment
								,i.AddedByServiceNumber
								,i.DateAdded
								, GETDATE()
								, @Activity
						FROM inserted i
					END
					IF EXISTS(SELECT * FROM inserted) AND NOT EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'INSERT';
						INSERT INTO ReviewKeyPerformanceAreaAudit
							( ReviewKeyPerformanceAreaId
								,ReviewId
								,KeyPerformanceArea
								,ManagerComment
								,ModeratorComment
								,AddedByServiceNumber
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewKeyPerformanceAreaId
								,i.ReviewId
								,i.KeyPerformanceArea
								,i.ManagerComment
								,i.ModeratorComment
								,i.AddedByServiceNumber
								,i.DateAdded
								, GETDATE()
								, @Activity
						FROM inserted i
					END					
			END
		IF NOT EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
				BEGIN
					SET @Activity = 'DELETE';
					INSERT INTO ReviewKeyPerformanceAreaAudit
							( ReviewKeyPerformanceAreaId
								,ReviewId
								,KeyPerformanceArea
								,ManagerComment
								,ModeratorComment
								,AddedByServiceNumber
								,DateAdded
								,AuditDate
								,Activity
							)
					SELECT
							d.ReviewKeyPerformanceAreaId
								,d.ReviewId
								,d.KeyPerformanceArea
								,d.ManagerComment
								,d.ModeratorComment
								,d.AddedByServiceNumber
								,d.DateAdded
								, GETDATE()
								, @Activity
					FROM deleted d
				END
	END
	GO
ALTER TABLE [dbo].[ReviewKeyPerformanceArea] ENABLE TRIGGER [ReviewKeyPerformanceAreaAudit_Trigger]
GO