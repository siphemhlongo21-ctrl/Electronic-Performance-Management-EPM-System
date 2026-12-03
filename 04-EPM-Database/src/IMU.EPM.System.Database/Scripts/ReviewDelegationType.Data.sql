MERGE ReviewDelegationType AS target
USING
	(
		VALUES
		 (1, 'Allow delegatee to create plans', 'PlanCreation')
		,(2, 'Allow delegatee to do MTA', 'Midterm')
		,(3, 'Allow delegatee to do final review', 'Final')			
	) AS source(ReviewDelegationTypeId,Description, EnumDescription)
ON target.ReviewDelegationTypeId = source.ReviewDelegationTypeId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED  THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;