IF OBJECT_ID('ReviewKeyPerformanceArea') IS NULL
	BEGIN
		CREATE TABLE ReviewKeyPerformanceArea
		(
			ReviewKeyPerformanceAreaId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewId INT NOT NULL,
			KeyPerformanceArea VARCHAR(MAX) NOT NULL,			
			ManagerComment VARCHAR(MAX) NULL,
			ModeratorComment VARCHAR(MAX) NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId)
		)
	END

