IF OBJECT_ID(N'PlanApprovalStage') IS NULL
	BEGIN 
		CREATE TABLE PlanApprovalStage
		(
			PlanApprovalStageId INT NOT NULL IDENTITY PRIMARY KEY,
			Description VARCHAR(100) NOT NULL,
			EnumDescription VARCHAR(100) NOT NULL
		)
	END