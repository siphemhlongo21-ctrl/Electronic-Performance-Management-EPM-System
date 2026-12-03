IF OBJECT_ID('ReviewDelegation') IS NULL
	BEGIN
		CREATE TABLE ReviewDelegation
		(
			DelegationId INT PRIMARY KEY IDENTITY(1,1) NOT NULL,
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
			FOREIGN KEY (ReviewDelegationTypeId) REFERENCES ReviewDelegationType(ReviewDelegationTypeId),
			FOREIGN KEY (ReviewPeriodId) REFERENCES ReviewPeriod(ReviewPeriodId)
		)
	END