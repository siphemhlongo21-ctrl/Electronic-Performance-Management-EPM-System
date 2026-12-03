IF TYPE_ID(N'NotificationGroupType') IS NULL
	BEGIN
		CREATE TYPE NotificationGroupType AS TABLE
		(
			ServiceNumber VARCHAR(10) NOT NULL,
			FirstName VARCHAR(40) NOT NULL,	
			Surname VARCHAR(50) NOT NULL,
			IsManager BIT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL,
			Email VARCHAR(80) NOT NULL,
			DateEngaged DATE NOT NULL,
			TaskGrade VARCHAR(40) NOT NULL,
			Designation VARCHAR(40) NOT NULL,
			ActiveDirectoryUsername VARCHAR(255) NULL
		)
	END