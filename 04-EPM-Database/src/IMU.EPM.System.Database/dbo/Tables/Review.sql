IF OBJECT_ID('Review') IS NULL
	BEGIN
		CREATE TABLE Review
		(
			ReviewId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewPeriodId INT NOT NULL,
			ServiceNumber VARCHAR(10) NOT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			ModeratorServiceNumber VARCHAR(10) NULL,
			ReviewStatusId INT NOT NULL,
			IsLocked BIT NOT NULL DEFAULT(0),
			DateCreated DATETIME NOT NULL DEFAULT(GETDATE()),
			AddedByServiceNumber VARCHAR(10) NOT NULL,		
			FOREIGN KEY (ReviewPeriodId) REFERENCES ReviewPeriod(ReviewPeriodId),
			FOREIGN KEY (ReviewStatusId) REFERENCES ReviewStatus(ReviewStatusId)
		)
	END
