IF OBJECT_ID('ReviewExceptionAudit') IS NULL
	BEGIN
		CREATE TABLE ReviewExceptionAudit
		(
			AuditId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewExceptionId INT NOT NULL,			
			ExceptionServiceNumber VARCHAR(10) NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			ExceptionStartDate DATE NOT NULL,
			ExceptionEndDate DATE NOT NULL,
			ReviewPeriodId INT NOT NULL,
			ReviewExceptionTypeId	INT NOT NULL,
			IsDeleted BIT NOT NULL DEFAULT(0),
			AuditDate DATETIME NOT NULL DEFAULT(GETDATE()),
			Activity VARCHAR(6) NOT NULL
		)
	END