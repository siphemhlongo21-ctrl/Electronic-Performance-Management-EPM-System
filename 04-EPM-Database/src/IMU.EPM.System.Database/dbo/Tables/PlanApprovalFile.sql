IF OBJECT_ID(N'PlanApprovalFile') IS NULL
	BEGIN
		CREATE TABLE PlanApprovalFile
		(
			PlanApprovalFileId INT NOT NULL IDENTITY(1,1) PRIMARY KEY,
			ReviewId INT NOT NULL,
			PlanApprovalStageId INT NOT NULL,
			FileName VARCHAR(250) NOT NULL,
			SharepointLink VARCHAR(MAX) NOT NULL,
			AddedBy VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId),
			FOREIGN KEY (PlanApprovalStageId) REFERENCES PlanApprovalStage(PlanApprovalStageId)
		)
	END