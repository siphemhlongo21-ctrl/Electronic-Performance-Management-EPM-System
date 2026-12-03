IF OBJECT_ID(N'PlanApprovalFileAudit') IS NULL
	BEGIN
		CREATE TABLE PlanApprovalFileAudit
		(
			AuditId INT PRIMARY KEY NOT NULL IDENTITY(1,1),
			PlanApprovalFileId INT NOT NULL,
			ReviewId INT NOT NULL,
			PlanApprovalStageId INT NOT NULL,
			FileName VARCHAR(250) NOT NULL,
			SharepointLink VARCHAR(MAX) NOT NULL,
			AddedBy VARCHAR(10) NOT NULL,
			DateAdded DATETIME NOT NULL,
			AuditDate DATETIME NOT NULL DEFAULT(GETDATE()),
			Activity VARCHAR(6) NOT NULL
		)
	END