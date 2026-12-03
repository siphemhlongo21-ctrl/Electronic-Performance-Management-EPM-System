MERGE PlanApprovalStage AS target
USING
	(
		VALUES
		 (1, 'Plan Creation', 'PlanCreation')
		,(2, 'Midterm Amendments', 'Midterm')
		,(3, 'Final Review', 'FinalReview')
		,(4, 'Moderation', 'Moderation')	
	) AS source(PlanApprovalStageId,Description, EnumDescription)
ON target.PlanApprovalStageId = source.PlanApprovalStageId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;