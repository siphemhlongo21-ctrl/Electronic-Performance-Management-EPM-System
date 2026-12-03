IF OBJECT_ID(N'ReviewFileUploadLink') IS NULL
	BEGIN
		CREATE TABLE ReviewFileUploadLink
		(
			ReviewFileUploadLinkId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
			ReviewId INT NOT NULL,
			Title VARCHAR(250) NOT NULL,
			Link VARCHAR(2000) NOT NULL,
			ReviewFileTypeId INT NOT NULL,
			AddedBy VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId),
			FOREIGN KEY (ReviewFileTypeId) REFERENCES ReviewFileType(ReviewFileTypeId)
		)
	END