MERGE ReviewStatus AS target
USING
	(
		VALUES
		 (1, 'Creation', 'Creation')
		,(2, 'Pending Plan Approval', 'PendingApproval')
		,(3, 'Pending MidTerm Review', 'PendingMidTermReview')
		,(4, 'Pending MidTerm Signature', 'PendingMidTermSignature')
		,(5, 'Pending Final Review', 'PendingFinalReview')
		,(6, 'Pending Final Signature', 'PendingFinalSignature')
		,(7, 'Pending Moderation', 'PendingModeration')
		,(8, 'Pending Manager Moderation Signature', 'PendingManagerModerationSignature')
		,(9, 'Pending Moderation Signature', 'PendingModerationSignature')
		,(10, 'Complete', 'Complete')

	) AS source(ReviewStatusId,Description, EnumDescription)
ON target.ReviewStatusId = source.ReviewStatusId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;