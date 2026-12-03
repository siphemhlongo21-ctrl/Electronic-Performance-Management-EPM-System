IF OBJECT_ID('ReviewStatus') IS NULL
	BEGIN
		CREATE TABLE ReviewStatus
		(
			ReviewStatusId INT NOT NULL IDENTITY PRIMARY KEY,
			Description VARCHAR(100) NOT NULL,
			EnumDescription VARCHAR(100) NOT NULL
		)
	END