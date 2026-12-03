IF OBJECT_ID('ReviewLink') IS NULL
	BEGIN
		CREATE TABLE ReviewLink
		(
			ReviewLinkId INT NOT NULL IDENTITY PRIMARY KEY,
			LockedReviewId INT NOT NULL,
			CloneReviewId INT NOT NULL
		)
	END