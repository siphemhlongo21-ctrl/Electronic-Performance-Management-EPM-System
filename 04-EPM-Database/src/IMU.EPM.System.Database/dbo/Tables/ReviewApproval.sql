IF OBJECT_ID('ReviewApproval') IS NULL
	BEGIN
		CREATE TABLE ReviewApproval
		(
			ReviewApprovalId INT NOT NULL IDENTITY PRIMARY KEY,
			ReviewId INT NOT NULL,
			ReviewStatusId INT NOT NULL,
			Approved BIT NOT NULL DEFAULT(0),
			DateOfApproval DATETIME NOT NULL DEFAULT(GETDATE()),
			ApproverServiceNumber VARCHAR(10) NOT NULL,
			Comment VARCHAR(2000) NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId),
			FOREIGN KEY (ReviewStatusId) REFERENCES ReviewStatus(ReviewStatusId)
		)
	END