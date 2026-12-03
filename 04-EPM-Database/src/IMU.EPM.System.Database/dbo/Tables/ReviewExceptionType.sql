IF OBJECT_ID('ReviewExceptionType') IS NULL
	BEGIN
		CREATE TABLE ReviewExceptionType
		(
			ReviewExceptionTypeId	INT NOT NULL PRIMARY KEY IDENTITY,
			Description VARCHAR(250) NOT NULL,
			EnumDescription VARCHAR(250) NOT NULL
		)
	END