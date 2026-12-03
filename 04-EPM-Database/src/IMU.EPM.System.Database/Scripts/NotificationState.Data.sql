MERGE NotificationState AS target
USING
	(
		VALUES
		 (1, 'Process Started', 'Started')
		,(2, 'Process Failed', 'Failed')
		,(3, 'Completed With Errors', 'CompletedWithErrors')
		,(4, 'Process Completed', 'Completed')	
		
	) AS source(NotificationStateId,Description, EnumDescription)
ON target.NotificationStateId = source.NotificationStateId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;
