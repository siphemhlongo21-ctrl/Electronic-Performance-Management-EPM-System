IF OBJECT_ID('ReviewException') IS NULL
	BEGIN
		CREATE TABLE ReviewException
		(
			ReviewExceptionId INT NOT NULL IDENTITY PRIMARY KEY,			
			ExceptionServiceNumber VARCHAR(10) NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			ExceptionStartDate DATE NOT NULL,
			ExceptionEndDate DATE NOT NULL,
			ReviewPeriodId INT NOT NULL,
			ReviewExceptionTypeId	INT NOT NULL,
			IsDeleted BIT NOT NULL DEFAULT(0),
			FOREIGN KEY (ReviewPeriodId) REFERENCES ReviewPeriod(ReviewPeriodId),
			FOREIGN KEY (ReviewExceptionTypeId) REFERENCES ReviewExceptionType(ReviewExceptionTypeId)
		)
	END