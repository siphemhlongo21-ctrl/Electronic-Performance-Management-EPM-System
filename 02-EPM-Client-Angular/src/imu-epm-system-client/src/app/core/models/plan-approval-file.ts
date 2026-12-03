export interface IPlanApprovalFile{
  planApprovalFileId: number;
  reviewId: number;
  planApprovalStageId: number;
  fileBase64: string;
  fileName: string;
  addedBy: string;
  addedByFullName: string;
  dateAdded: string;
}
