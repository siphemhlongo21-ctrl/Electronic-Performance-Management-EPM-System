IF TYPE_ID('PlanTransfer') IS NULL
	BEGIN
		CREATE TYPE PlanTransfer AS TABLE 
		(			
			ServiceNumber VARCHAR(10) NOT NULL,
			ManagerServiceNumber VARCHAR(10) NOT NULL
		)
	END