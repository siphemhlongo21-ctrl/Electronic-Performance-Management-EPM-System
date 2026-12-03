IF OBJECT_ID(N'ReviewDelegationAudit_Trigger') IS NOT NULL
	BEGIN
		DROP TRIGGER ReviewDelegationAudit_Trigger
	END
GO

CREATE TRIGGER ReviewDelegationAudit_Trigger ON dbo.ReviewDelegation	AFTER INSERT, UPDATE, DELETE 
	NOT FOR REPLICATION
AS
	BEGIN
		SET NOCOUNT ON
		DECLARE @Activity VARCHAR(6);
		IF UPDATE(DelegateeServiceNumber) OR UPDATE(ReviewDelegationTypeId) OR UPDATE(StartDate) OR UPDATE(EndDate) OR UPDATE(IsActive)
			BEGIN				
				IF EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'UPDATE';
						INSERT INTO ReviewDelegationAudit
							( DelegationId
								,ReviewDelegationTypeId
								,ReviewPeriodId
								,ManagerServiceNumber
								,DelegateeServiceNumber
								,AddedByServiceNumber
								,StartDate
								,EndDate
								,LastUpdated
								,DateAdded
								,IsActive
								,AuditDate
								,Activity
							)
						SELECT
								i.DelegationId
								,i.ReviewDelegationTypeId
								,i.ReviewPeriodId
								,i.ManagerServiceNumber
								,i.DelegateeServiceNumber
								,i.AddedByServiceNumber
								,i.StartDate
								,i.EndDate
								,i.LastUpdated
								,i.DateAdded
								,i.IsActive
								, GETDATE()
								, @Activity
						FROM inserted i
					END
					IF EXISTS(SELECT * FROM inserted) AND NOT EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'INSERT';
						INSERT INTO ReviewDelegationAudit
							( DelegationId
								,ReviewDelegationTypeId
								,ReviewPeriodId
								,ManagerServiceNumber
								,DelegateeServiceNumber
								,AddedByServiceNumber
								,StartDate
								,EndDate
								,LastUpdated
								,DateAdded
								,IsActive
								,AuditDate
								,Activity
							)
						SELECT
								i.DelegationId
								,i.ReviewDelegationTypeId
								,i.ReviewPeriodId
								,i.ManagerServiceNumber
								,i.DelegateeServiceNumber
								,i.AddedByServiceNumber
								,i.StartDate
								,i.EndDate
								,i.LastUpdated
								,i.DateAdded
								,i.IsActive
								, GETDATE()
								, @Activity
						FROM inserted i
					END					
			END
		IF NOT EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
				BEGIN
					SET @Activity = 'DELETE';
					INSERT INTO ReviewDelegationAudit
							( DelegationId
								,ReviewDelegationTypeId
								,ReviewPeriodId
								,ManagerServiceNumber
								,DelegateeServiceNumber
								,AddedByServiceNumber
								,StartDate
								,EndDate
								,LastUpdated
								,DateAdded
								,IsActive
								,AuditDate
								,Activity
							)
					SELECT
							d.DelegationId
								,d.ReviewDelegationTypeId
								,d.ReviewPeriodId
								,d.ManagerServiceNumber
								,d.DelegateeServiceNumber
								,d.AddedByServiceNumber
								,d.StartDate
								,d.EndDate
								,d.LastUpdated
								,d.DateAdded
								,d.IsActive
								, GETDATE()
								, @Activity
					FROM deleted d
				END
	END
	GO
ALTER TABLE [dbo].[ReviewDelegation] ENABLE TRIGGER [ReviewDelegationAudit_Trigger]
GO