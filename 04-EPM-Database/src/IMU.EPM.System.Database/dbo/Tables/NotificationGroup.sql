IF OBJECT_ID(N'NotificationGroup') IS NULL
	BEGIN
		CREATE TABLE NotificationGroup
		(
			ServiceNumber VARCHAR(10) NOT NULL PRIMARY KEY,
			FirstName VARCHAR(40) NOT NULL,	
			Surname VARCHAR(50) NOT NULL,
			IsManager BIT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			Email VARCHAR(80) NOT NULL,
			DateEngaged DATE NOT NULL,
			TaskGrade VARCHAR(40) NOT NULL,
			Designation VARCHAR(40) NOT NULL,
			ActiveDirectoryUsername VARCHAR(255) NULL,
		)
	END