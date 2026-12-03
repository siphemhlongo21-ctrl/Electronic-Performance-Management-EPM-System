IF OBJECT_ID('EpmUserPasswordHistory') IS NULL
	BEGIN
		CREATE TABLE EpmUserPasswordHistory
		(
			EpmUserPasswordHistoryId INT NOT NULL PRIMARY KEY IDENTITY(1,1),
			UserId INT  NOT NULL,			
			PasswordHash VARCHAR(MAX) NOT NULL,
			DateAdded DATETIME NOT NULL DEFAULT(GETDATE()),
			FOREIGN KEY (UserId) REFERENCES EpmUser(UserId)
		)
	END