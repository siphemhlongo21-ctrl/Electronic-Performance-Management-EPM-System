IF OBJECT_ID(N'CompletedProcess') IS NULL
	BEGIN
		CREATE TABLE CompletedProcess
		(
			CompletedProcessId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
			ProcessTypeId INT NOT NULL,
			NotificationStateId INT NOT NULL,
			ReviewPeriodId INT NOT NULL,
			Message VARCHAR(MAX) NULL,
			LastUpdated DATETIME NOT NULL,
			FOREIGN KEY (ReviewPeriodId) REFERENCES ReviewPeriod(ReviewPeriodId),
			FOREIGN KEY (ProcessTypeId) REFERENCES ProcessType(ProcessTypeId),
			FOREIGN KEY (NotificationStateId) REFERENCES NotificationState(NotificationStateId)
		)
	END