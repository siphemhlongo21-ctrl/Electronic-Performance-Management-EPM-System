IF OBJECT_ID('ReviewKeyPerformanceAreaType') IS NULL
	BEGIN
		CREATE TYPE ReviewKeyPerformanceAreaType AS TABLE 
		(
			ReviewKeyPerformanceAreaId INT NOT NULL,
			ReviewId INT NOT NULL,
			KeyPerformanceArea VARCHAR(2000) NOT NULL,
			Weighting INT NOT NULL,
			MidTermScore INT NULL,
			FinalScore INT NULL,
			Report VARCHAR(2000) NULL,
			ManagerComment VARCHAR(2000) NULL,
			ModeratorComment VARCHAR(2000) NULL	
		)
	END