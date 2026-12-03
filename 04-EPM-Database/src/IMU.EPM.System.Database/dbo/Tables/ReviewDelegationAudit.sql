IF OBJECT_ID('ReviewDelegationAudit') IS NULL
	BEGIN
		CREATE TABLE ReviewDelegationAudit
		(
			AuditId INT PRIMARY KEY IDENTITY NOT NULL,
			DelegationId INT NOT NULL,
			ReviewDelegationTypeId INT NOT NULL,
			ReviewPeriodId INT NOT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			DelegateeServiceNumber VARCHAR(10) NOT NULL,
			AddedByServiceNumber VARCHAR(10) NOT NULL,
			StartDate DATETIME NOT NULL,
			EndDate DATETIME NOT NULL,
			LastUpdated DATETIME NOT NULL,
			DateAdded DATETIME NOT NULL,
			IsActive BIT NOT NULL,
			AuditDate DATETIME NOT NULL DEFAULT(GETDATE()),
			Activity VARCHAR(6) NOT NULL
		)
	END