IF OBJECT_ID('ReviewKeyPerformanceAreaAudit') IS NULL
	BEGIN
		CREATE TABLE ReviewKeyPerformanceAreaAudit
		(
			AuditId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewKeyPerformanceAreaId INT NOT NULL,
			ReviewId INT NOT NULL,
			KeyPerformanceArea VARCHAR(MAX) NOT NULL,			
			ManagerComment VARCHAR(MAX) NULL,
			ModeratorComment VARCHAR(MAX) NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			AuditDate DATETIME NOT NULL DEFAULT(GETDATE()),
			Activity VARCHAR(6) NOT NULL
		)
	END