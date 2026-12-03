export interface IReviewFile{
  reviewFileId: number;
  reviewId: number;
  fileBase64: string;
  fileName: string;
  title: string;
  reviewFileTypeId: number;
  addedBy: string;
  dateAdded: string;
  fileTypeDescription: string;
}
