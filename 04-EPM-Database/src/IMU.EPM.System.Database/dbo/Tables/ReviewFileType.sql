IF OBJECT_ID('ReviewFileType') IS NULL
	BEGIN
		CREATE TABLE ReviewFileType
		(
			ReviewFileTypeId INT IDENTITY NOT NULL PRIMARY KEY,
			Description VARCHAR(100),
			EnumDescription VARCHAR(100)
		)
	END