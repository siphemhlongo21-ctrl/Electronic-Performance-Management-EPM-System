IF OBJECT_ID('ReviewIndicatorAudit') IS NULL
	BEGIN
		CREATE TABLE ReviewIndicatorAudit
		(
			AuditId INT PRIMARY KEY IDENTITY NOT NULL,
			ReviewIndicatorId INT NOT NULL,
			ReviewKeyPerformanceAreaId INT NOT NULL,
			Indicator VARCHAR(MAX) NOT NULL,
			Weighting INT NOT NULL,
			MidTermScore INT NULL,
			MidTermWeightedScore DECIMAL(3,2) NULL,
			FinalScore INT NULL,
			FinalWeightedScore DECIMAL(3,2) NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL,
			AuditDate DATETIME NOT NULL DEFAULT(GETDATE()),
			Activity VARCHAR(6) NOT NULL
		)
	END