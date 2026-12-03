MERGE ReviewFileType AS target
USING
		(
			VALUES
				(1,'CoachingReport','CoachingReport')
				,(2, 'Evidence', 'Evidence')
				,(3, 'MtaReport','MtaReport')
		) AS source(ReviewFileTypeId,Description, EnumDescription)
ON	target.ReviewFileTypeId = source.ReviewFileTypeId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;