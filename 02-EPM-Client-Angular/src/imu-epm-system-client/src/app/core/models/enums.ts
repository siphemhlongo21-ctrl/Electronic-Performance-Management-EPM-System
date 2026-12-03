export enum ReviewDelegationType {
  "PlanCreation" = 1,
  "Midterm" = 2,
  "Final" = 3,
  "AssignPlan" = 4,
  "CopyPlan" = 5
}

export enum ReviewStage {
  "PlanCreation" = 1,
  "Midterm" = 2,
  "FinalReview" = 3,
  "Moderation" = 4
}

export enum ReviewTypeEnum {
  MidtermReview = 1,
  FinalReview = 2,
  Moderation = 3
}

export enum ExceptionType {
  AllowPlanCreationExistingEmployee = 1,
  AllowMidTermReview = 2,
  AllowMidTermReviewAddKpa = 3,
  AllowFinalReview = 4
};

export enum ApprovalStage {
  PlanCreation = 1,
  Midterm = 2,
  FinalReview = 3,
  Moderation = 4
};

export enum ReviewStatus {
  Creation = 1,
  PendingApproval = 2,
  PendingMidtermReview = 3,
  PendingMidTermSignature = 4,
  PendingFinalReview = 5,
  PendingFinalSignature = 6,
  PendingModeration = 7,
  PendingManagerModerationSignature = 8,
  PendingModerationSignature = 9,
  Complete = 10
};

export enum ReviewFileType {
  CoachingReport = 1,
  Evidence = 2
};
