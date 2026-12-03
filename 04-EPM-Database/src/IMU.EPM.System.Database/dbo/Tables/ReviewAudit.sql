IF OBJECT_ID('ReviewAudit') IS NULL
	BEGIN
		CREATE TABLE ReviewAudit
		(
			AuditId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewId INT NOT NULL,
			ReviewPeriodId INT NOT NULL,
			ServiceNumber VARCHAR(10) NOT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			ModeratorServiceNumber VARCHAR(10) NULL,
			ReviewStatusId INT NOT NULL,
			IsLocked BIT NOT NULL DEFAULT(0),
			DateCreated DATETIME NOT NULL DEFAULT(GETDATE()),
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			AuditDate DATETIME NOT NULL DEFAULT(GETDATE()),
			Activity VARCHAR(6) NOT NULL
		)
	END
