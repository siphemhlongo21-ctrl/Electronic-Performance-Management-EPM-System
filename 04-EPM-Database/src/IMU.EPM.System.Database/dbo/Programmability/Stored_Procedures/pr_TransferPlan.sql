IF OBJECT_ID(N'pr_TransferPlan') IS NOT NULL
	BEGIN 
		DROP PROCEDURE pr_TransferPlan
	END
GO
CREATE PROCEDURE pr_TransferPlan
	@ReviewId INT,
	@ReviewPeriodId INT,	
	@Transfer PlanTransfer READONLY,
	@AddedByServiceNumber VARCHAR(10)
AS
	BEGIN
		BEGIN TRY
			BEGIN TRAN				

				DECLARE @ManagerServiceNumber VARCHAR(10);

				SELECT @ManagerServiceNumber = ManagerServiceNumber 
				FROM Review
				WHERE ReviewId = @ReviewId
				
				DECLARE @ReviewIds TABLE(ReviewId INT);	
				
				INSERT INTO Review
					( ReviewPeriodId
					, ServiceNumber
					, ManagerServiceNumber
					, ReviewStatusId
					, IsLocked
					, DateCreated
					, AddedByServiceNumber
					)
				OUTPUT inserted.ReviewId
				INTO @ReviewIds (ReviewId)
				SELECT @ReviewPeriodId
					, ServiceNumber
					, @ManagerServiceNumber
					, 1
					, 0
					, GETDATE()
					, @AddedByServiceNumber
				FROM @Transfer	

				INSERT INTO ReviewObjective
					(	ReviewId 
						, DepartmentObjective
						, JobObjective
						, AddedByServiceNumber
						, DateAdded
					)
				SELECT i.ReviewId
					, ro.DepartmentObjective
					, ro.JobObjective
					, @AddedByServiceNumber
					, GETDATE()
				FROM ReviewObjective ro
				CROSS JOIN @ReviewIds i	
				WHERE ro.ReviewId = @ReviewId

				INSERT INTO Competency
						( ReviewCompetency
						, PerformanceStandard
						, Remark
						, AddedByServiceNumber
						, DateAdded
						, ReviewId
						)
					SELECT co.ReviewCompetency
						, co.PerformanceStandard
						, co.Remark
						, @AddedByServiceNumber
						, GETDATE()
						, i.ReviewId
					FROM Competency co
					CROSS JOIN @ReviewIds i	
					WHERE co.ReviewId = @ReviewId

					INSERT INTO ReviewLearningPlan
						( SkillsPerformanceGap
						, OutcomeExpected
						, TrainingDevelopmentActivity
						, ModeOfDelivery
						, StartDate
						, EndDate
						, OpportunityCreated
						, SupportPerson
						, AddedByServiceNumber
						, DateAdded
						, ReviewId
						)
					SELECT SkillsPerformanceGap
						, lp.OutcomeExpected
						, lp.TrainingDevelopmentActivity
						, lp.ModeOfDelivery
						, lp.StartDate
						, lp.EndDate
						, lp.OpportunityCreated
						, lp.SupportPerson
						, @AddedByServiceNumber
						, GETDATE()
						, i.ReviewId
					FROM ReviewLearningPlan lp
					CROSS JOIN @ReviewIds i	
					WHERE lp.ReviewId = @ReviewId
				
				DECLARE @KpaIds TABLE( NewReviewKeyPerformanceAreaId INT
										, OldReviewKeyPerformanceAreaId INT
										, Indicator VARCHAR(2000)
										, Weighting INT
										);

				MERGE ReviewKeyPerformanceArea tg
				USING
					(
						SELECT -1 as indexPosition
							 , i.ReviewId 
							 , kpa.ReviewKeyPerformanceAreaId
							 , kpa.KeyPerformanceArea							
							 , AddedByServiceNumber
							 , DateAdded
						FROM ReviewKeyPerformanceArea kpa
						CROSS JOIN @ReviewIds i
						WHERE kpa.ReviewId = @ReviewId
					) AS src
				ON tg.ReviewKeyPerformanceAreaId = src.indexPosition
				WHEN NOT MATCHED THEN
					INSERT ( KeyPerformanceArea							
							, AddedByServiceNumber
							, DateAdded
							, ReviewId
							)
					VALUES ( src.KeyPerformanceArea
							, @AddedByServiceNumber
							, GETDATE()
							, src.ReviewId
						   )
					OUTPUT Inserted.ReviewKeyPerformanceAreaId, src.ReviewKeyPerformanceAreaId
					INTO @KpaIds( NewReviewKeyPerformanceAreaId, OldReviewKeyPerformanceAreaId);
				
				INSERT INTO ReviewIndicator
					(	ReviewKeyPerformanceAreaId
						, Indicator
						, Weighting
						, AddedByServiceNumber
						, DateAdded
					)
				SELECT k.NewReviewKeyPerformanceAreaId
					, r.Indicator
					, r.Weighting
					, @AddedByServiceNumber
					, GETDATE()
				FROM ReviewIndicator r
				CROSS JOIN @KpaIds k	
				WHERE r.ReviewKeyPerformanceAreaId = k.OldReviewKeyPerformanceAreaId			
									
			COMMIT TRAN
		END TRY
		BEGIN CATCH			
			ROLLBACK TRAN
		END CATCH
	END
GO
