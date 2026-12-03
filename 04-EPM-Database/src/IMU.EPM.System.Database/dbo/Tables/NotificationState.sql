IF OBJECT_ID(N'NotificationState') IS NULL
	BEGIN
		CREATE TABLE NotificationState
		(
			NotificationStateId INT NOT NULL IDENTITY PRIMARY KEY,
			Description VARCHAR(250) NOT NULL,
			EnumDescription VARCHAR(250) NOT NULL
		)
	END