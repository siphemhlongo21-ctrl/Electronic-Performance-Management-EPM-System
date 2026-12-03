IF OBJECT_ID('ReviewPeriod') IS NULL
	BEGIN
		CREATE TABLE ReviewPeriod
		(
			ReviewPeriodId INT PRIMARY KEY IDENTITY NOT NULL,
			Period VARCHAR(9) NOT NULL,
			PlanCreationStartDate DATE NOT NULL,
			PlanCreationEndDate DATE NOT NULL,
			MidTermReviewStartDate DATE NOT NULL,
			MidTermReviewEndDate DATE NOT NULL,
			FinalReviewStartDate DATE NOT NULL,
			FinalReviewEndDate DATE NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			Active BIT NOT NULL
		)
	END
