IF OBJECT_ID('ReviewIndicator') IS NULL
	BEGIN
		CREATE TABLE ReviewIndicator
		(
			ReviewIndicatorId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewKeyPerformanceAreaId INT NOT NULL,
			Indicator VARCHAR(MAX) NOT NULL,
			Weighting INT NOT NULL,
			MidTermScore INT NULL,
			MidTermWeightedScore DECIMAL(3,2) NULL,
			FinalScore INT NULL,
			FinalWeightedScore DECIMAL(3,2) NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			FOREIGN KEY (ReviewKeyPerformanceAreaId) REFERENCES ReviewKeyPerformanceArea(ReviewKeyPerformanceAreaId)
		)
	END
