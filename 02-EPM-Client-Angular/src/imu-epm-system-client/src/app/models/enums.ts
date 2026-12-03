export var reviewStatus = Object.freeze({
  "creation": 1,
  "PendingApproval": 2,
  "pendingMidtermReview": 3,
  "PendingMidTermSignature": 4,
  "pendingFinalReview": 5,
  "pendingFinalSignature": 6,
  "pendingModeration": 7,
  "pendingManagerModerationSignature": 8,
  "pendingModerationSignature": 9,
  "complete": 10
});

export var commentType = Object.freeze({
  "planRejection": 1,
  "managerComment": 2,
  "moderatorComment": 3
});

export var reviewType = Object.freeze({
  "midTermReview": 1,
  "finalReview": 2,
  "moderateReview": 3
});

export var reviewFileType = Object.freeze({
  "CoachingReport": 1,
  "Evidence": 2
});

export var messageType = Object.freeze({
  'Error': 1,
  'Information': 2,
  'Success': 3,
  'Warning': 4
});

export var exceptionType = Object.freeze({
  "AllowPlanCreationExistingEmployee": 1,
  "AllowMidTermReview": 2,
  "AllowMidTermReviewAddKpa": 3,
  "AllowFinalReview": 4
});

export var planApprovalStage = Object.freeze({
  "PlanCreation": 1,
  "Midterm": 2,
  "FinalReview": 3,
  "Moderation": 4
});

export var reviewStage = Object.freeze({
  "PlanCreation": 1,
  "Midterm": 2,
  "FinalReview": 3,
  "Moderation": 4
});

export var reviewDelegationType = Object.freeze({
  "PlanCreation": 1,
  "Midterm": 2,
  "Final": 3
});

