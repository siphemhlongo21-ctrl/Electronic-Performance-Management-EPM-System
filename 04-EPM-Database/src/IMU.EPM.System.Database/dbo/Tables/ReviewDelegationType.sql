IF OBJECT_ID(N'ReviewDelegationType') IS NULL
	BEGIN
		CREATE TABLE ReviewDelegationType
		(
			ReviewDelegationTypeId INT NOT NULL PRIMARY KEY IDENTITY,
			Description VARCHAR(250) NOT NULL,
			EnumDescription VARCHAR(250) NOT NULL
		)
	END