IF OBJECT_ID(N'NewCommerNotification') IS NULL
	BEGIN
		CREATE TABLE NewCommerNotification
		(
			NewCommerNotificationId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
			Notification VARCHAR(2000) NOT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			EmployeeServiceNumber VARCHAR(10) NOT NULL,
			Deleted BIT NOT NULL DEFAULT(0),
			Relayed BIT NOT NULL DEFAULT(0),
			ReviewPeriodId INT NOT NULL,
			DateCreated DATETIME NOT NULL DEFAULT(GETDATE()),
			RelayedToServiceNumber VARCHAR(10) NULL,
			DateRelayed DATETIME NULL,
			FOREIGN KEY (ReviewPeriodId) REFERENCES ReviewPeriod(ReviewPeriodId)
		)
	END