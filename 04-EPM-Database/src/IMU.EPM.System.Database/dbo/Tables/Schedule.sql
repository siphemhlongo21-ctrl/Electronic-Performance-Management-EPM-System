IF OBJECT_ID(N'Schedule') IS NULL
	BEGIN
		CREATE TABLE Schedule
		(
			ScheduleId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
			ServiceNumber VARCHAR(10),
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			ReviewPeriodId INT NOT NULL,
			Location VARCHAR(250) NOT NULL,
			Title VARCHAR(50) NOT NULL,
			Notification VARCHAR(2000) NOT NULL,
			DateFrom DATETIME NOT NULL,
			DateTo DATETIME NOT NULL,
			DateScheduled DATETIME NOT NULL,			
			IsDeleted BIT NOT NULL,
			FOREIGN KEY (ReviewPeriodId) REFERENCES ReviewPeriod(ReviewPeriodId)
		)
	END