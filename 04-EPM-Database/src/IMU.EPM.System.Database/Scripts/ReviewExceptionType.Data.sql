MERGE ReviewExceptionType AS target
USING
		(
			VALUES
				 (1,'Allow Plan Creation For Existing Employees','AllowPlanCreationExistingEmployee')
				,(2, 'Allow Mid-Term Review', 'AllowMidTermReview')
				,(3, 'Allow Mid-Term Review Add Kpa', 'AllowMidTermReviewAddKpa')
				,(4, 'Allow Final Review','AllowFinalReview')				
		) AS source(ReviewExceptionTypeId,Description, EnumDescription)
ON	target.ReviewExceptionTypeId = source.ReviewExceptionTypeId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;