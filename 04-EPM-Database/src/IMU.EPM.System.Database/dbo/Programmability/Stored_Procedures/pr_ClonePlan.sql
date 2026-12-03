IF OBJECT_ID(N'pr_ClonePlan') IS NOT NULL
	BEGIN 
		DROP PROCEDURE pr_ClonePlan
	END
GO
		CREATE PROCEDURE pr_ClonePlan @OldReviewId INT, @PlanApprovalStageId INT
		AS		
		BEGIN
			BEGIN TRY
				BEGIN TRAN
				
					INSERT INTO Review
						( ReviewPeriodId
						, ServiceNumber
						, ManagerServiceNumber
						, ModeratorServiceNumber
						, ReviewStatusId
						, IsLocked
						, DateCreated
						, AddedByServiceNumber
						)
					SELECT ReviewPeriodId
						, ServiceNumber
						, ManagerServiceNumber
						, ModeratorServiceNumber
						, ReviewStatusId
						, 1
						, DateCreated
						, AddedByServiceNumber
					FROM Review
					WHERE ReviewId = @OldReviewId
		
					DECLARE @NewReviewId INT;

					SELECT @NewReviewId = SCOPE_IDENTITY()

					INSERT INTO ReviewLink
						( LockedReviewId
						, CloneReviewId
						)
					VALUES
						( @NewReviewId
						, @OldReviewId
						)

					INSERT INTO ReviewObjective
						( DepartmentObjective
						, JobObjective
						, AddedByServiceNumber
						, DateAdded
						, ReviewId
						)
					SELECT DepartmentObjective
						, JobObjective
						, AddedByServiceNumber
						, DateAdded
						, @NewReviewId
					FROM ReviewObjective
					WHERE ReviewId = @OldReviewId 

					INSERT INTO Competency
						( ReviewCompetency
						, PerformanceStandard
						, Remark
						, AddedByServiceNumber
						, DateAdded
						, ReviewId
						)
					SELECT ReviewCompetency
						, PerformanceStandard
						, Remark
						, AddedByServiceNumber
						, DateAdded
						, @NewReviewId
					FROM Competency
					WHERE ReviewId = @OldReviewId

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
						, OutcomeExpected
						, TrainingDevelopmentActivity
						, ModeOfDelivery
						, StartDate
						, EndDate
						, OpportunityCreated
						, SupportPerson
						, AddedByServiceNumber
						, DateAdded
						, @NewReviewId
					FROM ReviewLearningPlan
					WHERE ReviewId = @OldReviewId

					INSERT INTO ReviewFile
						( ReviewId
						, SharepointLink
						, ReviewFileTypeId
						, Title
						, FileName
						, AddedBy
						, DateAdded
						)
					SELECT @NewReviewId
						, SharepointLink
						, ReviewFileTypeId
						, Title
						, FileName
						, AddedBy
						, DateAdded
					FROM ReviewFile
					WHERE ReviewId = @OldReviewId

					INSERT INTO PlanApprovalFile
						( ReviewId
						, PlanApprovalStageId
						, FileName
						, SharepointLink
						, AddedBy
						, DateAdded
						)
					SELECT @NewReviewId
						, PlanApprovalStageId
						, FileName
						, SharepointLink
						, AddedBy
						, DateAdded
					FROM PlanApprovalFile
					WHERE ReviewId = @OldReviewId
						AND PlanApprovalStageId = @PlanApprovalStageId

					DECLARE @index INT = 1;
					DECLARE @count INT;

					DECLARE @KeyPerformanceAreas TABLE(IndexPosition INT IDENTITY(1,1), OldKeyPerformanceAreaId INT)
					DECLARE @NewKeyPerformanceAreaId INT;
					DECLARE @OldKeyPerformanceAreaId INT;

					INSERT INTO @KeyPerformanceAreas
						( OldKeyPerformanceAreaId
						)
					SELECT ReviewKeyPerformanceAreaId
					FROM ReviewKeyPerformanceArea
					WHERE ReviewId = @OldReviewId

					SELECT @count = COUNT(*) 
					FROM @KeyPerformanceAreas

					WHILE(@index <= @count)
						BEGIN

							SELECT @OldKeyPerformanceAreaId = OldKeyPerformanceAreaId
							FROM @KeyPerformanceAreas
							WHERE IndexPosition = @index

							INSERT INTO ReviewKeyPerformanceArea
								( ReviewId
								, KeyPerformanceArea
								, ManagerComment
								, ModeratorComment
								, AddedByServiceNumber
								, DateAdded
								)
							SELECT @NewReviewId
								, KeyPerformanceArea
								, ManagerComment
								, ModeratorComment
								, AddedByServiceNumber
								, DateAdded
							FROM ReviewKeyPerformanceArea
							WHERE ReviewKeyPerformanceAreaId = @OldKeyPerformanceAreaId

							SELECT @NewKeyPerformanceAreaId = SCOPE_IDENTITY()

							INSERT INTO ReviewIndicator
								( ReviewKeyPerformanceAreaId
								, Indicator
								, Weighting
								, MidTermScore
								, MidTermWeightedScore
								, FinalScore
								, FinalWeightedScore
								, AddedByServiceNumber
								, DateAdded
								)
							SELECT @NewKeyPerformanceAreaId
								, Indicator
								, Weighting
								, MidTermScore
								, MidTermWeightedScore
								, FinalScore
								, FinalWeightedScore
								, AddedByServiceNumber
								, DateAdded
							FROM ReviewIndicator
							WHERE ReviewKeyPerformanceAreaId = @OldKeyPerformanceAreaId
				
							SELECT @index = @index + 1;
						END
				COMMIT TRAN
			END TRY
			BEGIN CATCH
				ROLLBACK TRAN	
			END CATCH
		END
GO
	