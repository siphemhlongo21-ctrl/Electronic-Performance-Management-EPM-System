IF OBJECT_ID('Competency') IS NULL
	BEGIN
		CREATE TABLE Competency
		(
			CompetencyId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewCompetency VARCHAR(MAX) NOT NULL,
			PerformanceStandard VARCHAR(MAX) NOT NULL,
			Remark VARCHAR(MAX) NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			ReviewId INT NOT NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId)
		)
	END