 
namespace IMU.EPM.System.BE 
{
  /// <summary>
  /// CommentType auto generated enumeration
  /// </summary>
  public enum CommentTypeEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// PlanRejection
    /// </summary>
     Planrejection = 1,

		/// <summary>
    /// ManagerComment
    /// </summary>
     Managercomment = 2,

		/// <summary>
    /// ModeratorComment
    /// </summary>
     Moderatorcomment = 3
	}

  /// <summary>
  /// EpmRole auto generated enumeration
  /// </summary>
  public enum EpmRoleEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Administrator
    /// </summary>
     Admin = 1
	}

  /// <summary>
  /// NotificationState auto generated enumeration
  /// </summary>
  public enum NotificationStateEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Process Started
    /// </summary>
     Started = 1,

		/// <summary>
    /// Process Failed
    /// </summary>
     Failed = 2,

		/// <summary>
    /// Completed With Errors
    /// </summary>
     Completedwitherrors = 3,

		/// <summary>
    /// Process Completed
    /// </summary>
     Completed = 4
	}

  /// <summary>
  /// PlanApprovalStage auto generated enumeration
  /// </summary>
  public enum PlanApprovalStageEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Plan Creation
    /// </summary>
     Plancreation = 1,

		/// <summary>
    /// Midterm Amendments
    /// </summary>
     Midterm = 2,

		/// <summary>
    /// Final Review
    /// </summary>
     Finalreview = 3,

		/// <summary>
    /// Moderation
    /// </summary>
     Moderation = 4
	}

  /// <summary>
  /// ProcessType auto generated enumeration
  /// </summary>
  public enum ProcessTypeEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Alert managers of plan creation dates
    /// </summary>
     Plancreation = 1,

		/// <summary>
    /// Alert managers of midterm review dates
    /// </summary>
     Midterm = 2,

		/// <summary>
    /// Alert managers of final review dates
    /// </summary>
     Final = 3,

		/// <summary>
    /// Alert manager to create plan for new commer
    /// </summary>
     Newcommer = 4,

		/// <summary>
    /// Get employee eligible for perfomance review from DRL
    /// </summary>
     Extractemployees = 5
	}

  /// <summary>
  /// ReviewDelegationType auto generated enumeration
  /// </summary>
  public enum ReviewDelegationTypeEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Allow delegatee to create plans
    /// </summary>
     Plancreation = 1,

		/// <summary>
    /// Allow delegatee to do MTA
    /// </summary>
     Midterm = 2,

		/// <summary>
    /// Allow delegatee to do final review
    /// </summary>
     Final = 3,

		/// <summary>
    /// Allow delegatee to assign plans to other managers.
    /// </summary>
     Assignplan = 4,

		/// <summary>
    /// Allow delegatee to do plans from previous financial years.
    /// </summary>
     Copyplan = 5
	}

  /// <summary>
  /// ReviewExceptionType auto generated enumeration
  /// </summary>
  public enum ReviewExceptionTypeEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Allow Plan Creation For Existing Employees
    /// </summary>
     Allowplancreationexistingemployee = 1,

		/// <summary>
    /// Allow Mid-Term Review
    /// </summary>
     Allowmidtermreview = 2,

		/// <summary>
    /// Allow Mid-Term Review Add Kpa
    /// </summary>
     Allowmidtermreviewaddkpa = 3,

		/// <summary>
    /// Allow Final Review
    /// </summary>
     Allowfinalreview = 4
	}

  /// <summary>
  /// ReviewFileType auto generated enumeration
  /// </summary>
  public enum ReviewFileTypeEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// CoachingReport
    /// </summary>
     Coachingreport = 1,

		/// <summary>
    /// Evidence
    /// </summary>
     Evidence = 2,

		/// <summary>
    /// MtaReport
    /// </summary>
     Mtareport = 3
	}

  /// <summary>
  /// ReviewStatus auto generated enumeration
  /// </summary>
  public enum ReviewStatusEnum
  {
		/// <summary>
		/// None
		/// </summary>

		None = 0,

		/// <summary>
    /// Creation
    /// </summary>
     Creation = 1,

		/// <summary>
    /// Pending Plan Approval
    /// </summary>
     Pendingapproval = 2,

		/// <summary>
    /// Pending MidTerm Review
    /// </summary>
     Pendingmidtermreview = 3,

		/// <summary>
    /// Pending MidTerm Signature
    /// </summary>
     Pendingmidtermsignature = 4,

		/// <summary>
    /// Pending Final Review
    /// </summary>
     Pendingfinalreview = 5,

		/// <summary>
    /// Pending Final Signature
    /// </summary>
     Pendingfinalsignature = 6,

		/// <summary>
    /// Pending Moderation
    /// </summary>
     Pendingmoderation = 7,

		/// <summary>
    /// Pending Manager Moderation Signature
    /// </summary>
     Pendingmanagermoderationsignature = 8,

		/// <summary>
    /// Pending Moderation Signature
    /// </summary>
     Pendingmoderationsignature = 9,

		/// <summary>
    /// Complete
    /// </summary>
     Complete = 10
	}

}
