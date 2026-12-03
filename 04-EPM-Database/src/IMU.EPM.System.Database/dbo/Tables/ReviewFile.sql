IF OBJECT_ID('ReviewFile') IS NULL
	BEGIN
		CREATE TABLE ReviewFile
		(
			ReviewFileId INT NOT NULL IDENTITY PRIMARY KEY,
			ReviewId INT NOT NULL,
			ReviewFileTypeId INT NOT NULL,
			Title VARCHAR(250) NOT NULL,
			FileName VARCHAR(250) NOT NULL,
			AddedBy VARCHAR(10) NOT NULL,
			SharepointLink VARCHAR(MAX) NOT NULL,
			DateAdded DATETIME NOT NULL,
			FOREIGN KEY (ReviewId) REFERENCES Review(ReviewId),
			FOREIGN KEY (ReviewFileTypeId) REFERENCES ReviewFileType(ReviewFileTypeId)
		)
	END