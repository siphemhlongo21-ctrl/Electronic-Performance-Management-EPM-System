IF OBJECT_ID(N'ReviewIndicatorAudit_Trigger') IS NOT NULL
	BEGIN
		DROP TRIGGER ReviewIndicatorAudit_Trigger
	END
GO

CREATE TRIGGER ReviewIndicatorAudit_Trigger ON dbo.ReviewIndicator	AFTER INSERT, UPDATE, DELETE 
	NOT FOR REPLICATION
AS
	BEGIN
		SET NOCOUNT ON
		DECLARE @Activity VARCHAR(6);
		IF UPDATE(Weighting) OR UPDATE(FinalScore)
			BEGIN				
				IF EXISTS(SELECT * FROM inserted) AND EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'UPDATE';
						INSERT INTO ReviewIndicatorAudit
							( ReviewIndicatorId
								,ReviewKeyPerformanceAreaId
								,Indicator
								,Weighting
								,MidTermScore
								,MidTermWeightedScore
								,FinalScore
								,FinalWeightedScore
								,AddedByServiceNumber
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewIndicatorId
								,i.ReviewKeyPerformanceAreaId
								,i.Indicator
								,i.Weighting
								,i.MidTermScore
								,i.MidTermWeightedScore
								,i.FinalScore
								,i.FinalWeightedScore
								,i.AddedByServiceNumber
								,i.DateAdded
								, GETDATE()
								, @Activity
						FROM inserted i
					END
					IF EXISTS(SELECT * FROM inserted) AND NOT EXISTS( SELECT * FROM deleted)
					BEGIN
						SET @Activity = 'INSERT';
						INSERT INTO ReviewIndicatorAudit
							( ReviewIndicatorId
								,ReviewKeyPerformanceAreaId
								,Indicator
								,Weighting
								,MidTermScore
								,MidTermWeightedScore
								,FinalScore
								,FinalWeightedScore
								,AddedByServiceNumber
								,DateAdded
								,AuditDate
								,Activity
							)
						SELECT
								i.ReviewIndicatorId
								,i.ReviewKeyPerformanceAreaId
								,i.Indicator
								,i.Weighting
								,i.MidTermScore
								,i.MidTermWeightedScore
								,i.FinalScore
								,i.FinalWeightedScore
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
					INSERT INTO ReviewIndicatorAudit
						( ReviewIndicatorId
							,ReviewKeyPerformanceAreaId
							,Indicator
							,Weighting
							,MidTermScore
							,MidTermWeightedScore
							,FinalScore
							,FinalWeightedScore
							,AddedByServiceNumber
							,DateAdded
							,AuditDate
							,Activity
						)
					SELECT
							d.ReviewIndicatorId
							,d.ReviewKeyPerformanceAreaId
							,d.Indicator
							,d.Weighting
							,d.MidTermScore
							,d.MidTermWeightedScore
							,d.FinalScore
							,d.FinalWeightedScore
							,d.AddedByServiceNumber
							,d.DateAdded
							, GETDATE()
							, @Activity
					FROM deleted d
				END
	END
	GO
ALTER TABLE [dbo].[ReviewIndicator] ENABLE TRIGGER [ReviewIndicatorAudit_Trigger]
GO