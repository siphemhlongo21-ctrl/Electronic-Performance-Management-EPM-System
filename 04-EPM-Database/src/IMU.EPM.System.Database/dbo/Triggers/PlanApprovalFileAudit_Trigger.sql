IF OBJECT_ID(N'PlanApprovalFileAudit_Trigger') IS NOT NULL
	BEGIN
		DROP TRIGGER PlanApprovalFileAudit_Trigger
	END
GO
CREATE TRIGGER PlanApprovalFileAudit_Trigger ON dbo.PlanApprovalFile	AFTER INSERT, UPDATE, DELETE 
	NOT FOR REPLICATION
AS
	BEGIN
		SET NOCOUNT ON
		DECLARE @Activity VARCHAR(6);
		IF UPDATE(SharepointLink) OR UPDATE(FileName) OR UPDATE(AddedBy)
			BEGIN				
				IF EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'UPDATE';
						INSERT INTO PlanApprovalFileAudit
							( PlanApprovalFileId
								,ReviewId
								,PlanApprovalStageId
								,FileName
								,SharepointLink
								,AddedBy
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								i.PlanApprovalFileId
								,i.ReviewId
								,i.PlanApprovalStageId
								,i.FileName
								,i.SharepointLink
								,i.AddedBy
								,i.DateAdded
								, GETDATE()
								, @Activity
						FROM inserted i
					END
					IF EXISTS(SELECT * FROM inserted) AND NOT EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'INSERT';
						INSERT INTO PlanApprovalFileAudit
							( PlanApprovalFileId
								,ReviewId
								,PlanApprovalStageId
								,FileName
								,SharepointLink
								,AddedBy
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								i.PlanApprovalFileId
								,i.ReviewId
								,i.PlanApprovalStageId
								,i.FileName
								,i.SharepointLink
								,i.AddedBy
								,i.DateAdded
								, GETDATE()
								, @Activity
						FROM inserted i
					END					
			END
		IF NOT EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
				BEGIN
					SET @Activity = 'DELETE';
					INSERT INTO PlanApprovalFileAudit
							( PlanApprovalFileId
								,ReviewId
								,PlanApprovalStageId
								,FileName
								,SharepointLink
								,AddedBy
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								d.PlanApprovalFileId
								,d.ReviewId
								,d.PlanApprovalStageId
								,d.FileName
								,d.SharepointLink
								,d.AddedBy
								,d.DateAdded
								, GETDATE()
								, @Activity
						FROM deleted d
				END
	END
	GO
ALTER TABLE [dbo].[PlanApprovalFile] ENABLE TRIGGER [PlanApprovalFileAudit_Trigger]
GO
