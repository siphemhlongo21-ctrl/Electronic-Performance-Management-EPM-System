MERGE EpmRole AS target
USING
	(
		VALUES
		 (1, 'Administrator', 'Admin')	

	) AS source(EpmRoleId,Description, EnumDescription)
ON target.EpmRoleId = source.EpmRoleId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;