MERGE ProcessType AS target
USING
	(
		VALUES
		 (1, 'Alert managers of plan creation dates', 'PlanCreation')
		,(2, 'Alert managers of midterm review dates', 'Midterm')
		,(3, 'Alert managers of final review dates', 'Final')
		,(4, 'Alert manager to create plan for new commer', 'NewCommer')	
		,(5, 'Get employee eligible for perfomance review from DRL', 'ExtractEmployees')	
	) AS source(ProcessTypeId,Description, EnumDescription)
ON target.ProcessTypeId = source.ProcessTypeId
WHEN NOT MATCHED THEN
	INSERT (Description, EnumDescription)
	VALUES (source.Description, source.EnumDescription)
WHEN MATCHED  THEN
	UPDATE SET
	target.Description = source.Description,
	target.EnumDescription = source.EnumDescription;
