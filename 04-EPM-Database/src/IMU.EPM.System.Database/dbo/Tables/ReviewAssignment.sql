IF OBJECT_ID('ReviewAssignment') IS NULL
	BEGIN 
		CREATE TABLE ReviewAssignment
		(
			ReviewAssignmentId INT NOT NULL IDENTITY PRIMARY KEY,
			ReviewId INT NOT NULL,
			AssigneeServiceNumber VARCHAR(10) NOT NULL,
			AssignmentDate DATETIME NOT NULL DEFAULT(GETDATE()),
			ReviewStatusId INT NOT NULL,
			FOREIGN KEY (ReviewStatusId) REFERENCES ReviewStatus(ReviewStatusId),
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId)
		)
	END