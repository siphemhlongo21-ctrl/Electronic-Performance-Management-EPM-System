MERGE CommentType AS target
USING
		(
			VALUES
				(1,'PlanRejection','PlanRejection')
				,(2, 'ManagerComment', 'ManagerComment')
				,(3, 'ModeratorComment','ModeratorComment')
		) AS source(CommentTypeId,Description, EnumDescription)
ON	target.CommentTypeId = source.CommentTypeId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;