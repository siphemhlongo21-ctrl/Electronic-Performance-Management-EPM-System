IF OBJECT_ID('ReviewComment') IS NULL
	BEGIN
		CREATE TABLE ReviewComment
		(
			CommentId INT NOT NULL IDENTITY PRIMARY KEY,
			CommentIdentifier INT NOT NULL,
			Comment VARCHAR(2000) NOT NULL,
			CommentTypeId INT NOT NULL,
			CommentedByServiceNumber VARCHAR(10),
			CommentDate DATETIME NOT NULL DEFAULT(GETDATE()),
			FOREIGN KEY (CommentTypeId) REFERENCES CommentType(CommentTypeId)
		)
	END