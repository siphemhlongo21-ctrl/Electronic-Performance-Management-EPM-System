IF OBJECT_ID('ReviewObjective') IS NULL
	BEGIN
		CREATE TABLE ReviewObjective
		(
			ReviewObjectiveId INT PRIMARY KEY IDENTITY NOT NULL,
			DepartmentObjective VARCHAR(MAX) NOT NULL,
			JobObjective VARCHAR(MAX) NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			ReviewId INT NOT NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId)
		)
	END

