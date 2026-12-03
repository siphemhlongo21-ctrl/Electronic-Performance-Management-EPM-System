IF OBJECT_ID('ReviewLearningPlan') IS NULL
	BEGIN
		CREATE TABLE ReviewLearningPlan
		(
			LearningPlanId INT PRIMARY KEY IDENTITY NOT NULL,
			SkillsPerformanceGap VARCHAR(MAX) NOT NULL,
			OutcomeExpected  VARCHAR(MAX) NOT NULL,
			TrainingDevelopmentActivity VARCHAR(MAX) NOT NULL,
			ModeOfDelivery VARCHAR(2000) NOT NULL,
			StartDate DATE NOT NULL,
			EndDate DATE NOT NULL,
			OpportunityCreated VARCHAR(MAX) NOT NULL,
			SupportPerson VARCHAR(2000) NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			ReviewId INT NOT NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId)
		)
	END