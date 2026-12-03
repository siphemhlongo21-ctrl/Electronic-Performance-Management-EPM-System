using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using IMU.EPM.System.DTO;
using IMU.EPM.System.Data.Repositories;
using IMU.EPM.System.Service.Contracts;
using System.Threading.Tasks;

namespace IMU.EPM.System.Service
{
  public class FileService : IFileService
  {
    private readonly IEpmRepositoryAsync<BE.ReviewFile> _fileRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewFileUploadLink> _linkRepository;
    private readonly IEpmRepositoryAsync<BE.PlanApprovalFile> _approvalFileRepository;
    private readonly IDrlRepositoryAsync<DrlEmployee> _employeeRepository;
    private readonly IEpmRepositoryAsync<BE.Review> _reviewRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
    private readonly IUnitOfWorkEpmAsync _epmUnitOfWork;

    public FileService(IEpmRepositoryAsync<BE.ReviewFile> fileRepository
      , IUnitOfWorkEpmAsync epmUnitOfWork
      , IEpmRepositoryAsync<BE.PlanApprovalFile> approvalFileRepository
      , IEpmRepositoryAsync<BE.ReviewFileUploadLink> linkRepository
      , IDrlRepositoryAsync<DrlEmployee> employeeRepository
      , IEpmRepositoryAsync<BE.Review> reviewRepository
      , IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository)
    {
      _fileRepository = fileRepository;
      _epmUnitOfWork = epmUnitOfWork;
      _approvalFileRepository = approvalFileRepository;
      _linkRepository = linkRepository;
      _reviewRepository = reviewRepository;
      _employeeRepository = employeeRepository;
      _periodRepository = periodRepository;
    }

    public void UploadFile(DTO.ReviewFile file)
    {
      if (file == null) throw new ArgumentNullException(nameof(file));
      var reviewFile = new BE.ReviewFile
      {
        ReviewId = file.ReviewId,
        FileName = file.FileName,
        Title = file.Title,
        AddedBy = file.AddedBy,
        DateAdded = DateTime.Now,
        ReviewFileTypeId = (ReviewFileTypeEnum)file.ReviewFileTypeId
      };
      if (!reviewFile.IsValid) throw new BusinessRuleViolation(reviewFile.Errors);
      SPFiles.UploadFile(file, out string sharePointLink);
      reviewFile.SharepointLink = sharePointLink;
      _fileRepository.Insert(reviewFile);
      _epmUnitOfWork.SaveChanges();
      file.ReviewFileId = reviewFile.ReviewFileId;
    }

    public void DeleteFile(int reviewFileId)
    {
      BE.ReviewFile file = _fileRepository.Find(reviewFileId);
      if (file == null) return;

      SPFiles.DeleteFile(file.SharepointLink);
      _fileRepository.Delete(reviewFileId);
      _epmUnitOfWork.SaveChanges();
    }

    public IEnumerable<DTO.ReviewFile> GetReviewFiles(int reviewId, int reviewFileTypeId)
    {
      return _fileRepository.Queryable()
        .Where(f => f.ReviewId == reviewId && f.ReviewFileTypeId == (ReviewFileTypeEnum)reviewFileTypeId)
        .AsEnumerable()
        .Select(file => new DTO.ReviewFile
        {
          ReviewFileId = file.ReviewFileId,
          ReviewId = file.ReviewId,
          Title = file.Title,
          AddedBy = file.AddedBy,
          DateAdded = file.DateAdded,
          ReviewFileTypeId = (int)file.ReviewFileTypeId,
          //FileBase64 = Convert.ToBase64String(file.File),
          FileName = file.FileName
        });
    }
    public DTO.PagedReviewFile GetReviewFiles(int reviewId, int start, int numberOfRecords)
    {
      start = start < 0 ? 0 : start;
      numberOfRecords = numberOfRecords <= 0 ? 10 : numberOfRecords;
      IQueryable<BE.ReviewFile> query = _fileRepository.Queryable()
        .Where(f => f.ReviewId == reviewId);
      var view = new PagedReviewFile
      {
        TotalResults = query.Count()
      };
      view.Data = query.OrderByDescending(f => f.ReviewFileId).Skip(start).Take(numberOfRecords)
        .AsEnumerable()
        .Select(file => new DTO.ReviewFile
        {
          ReviewFileId = file.ReviewFileId,
          ReviewId = file.ReviewId,
          Title = file.Title,
          AddedBy = file.AddedBy,
          DateAdded = file.DateAdded,
          ReviewFileTypeId = (int)file.ReviewFileTypeId,
          FileName = file.FileName
        }).ToList();
      view.FilteredResults = view.Data.Count;
      return view;
    }
    public DTO.ReviewFile GetFile(int reviewFileId)
    {
      return _fileRepository.Queryable()
        .Where(x => x.ReviewFileId == reviewFileId)
        .AsEnumerable()
        .Select(file => new DTO.ReviewFile
        {
          ReviewFileId = file.ReviewFileId,
          ReviewId = file.ReviewId,
          Title = file.Title,
          AddedBy = file.AddedBy,
          DateAdded = file.DateAdded,
          ReviewFileTypeId = (int)file.ReviewFileTypeId,
          FileBase64 = Convert.ToBase64String(SPFiles.DownloadFile(file.SharepointLink)),
          FileName = file.FileName
        }).FirstOrDefault();
    }

    public async Task UploadPlanApprovalFileAsync(DTO.PlanApprovalFile file)
    {
      if (file == null) throw new ArgumentException(nameof(file));
      if (string.IsNullOrWhiteSpace(file.FileBase64)) throw new BusinessRuleViolation("No file uploaded.");
      DTO.PlanApprovalFile approvalFile = GetPlanApprovalFile(file.ReviewId, file.PlanApprovalStageId);
      if (approvalFile != null) throw new BusinessRuleViolation("File already uploaded.");
      var planApprovalFile = new BE.PlanApprovalFile
      {
        PlanApprovalFileId = file.PlanApprovalFileId,
        ReviewId = file.ReviewId,
        FileName = file.FileName,
        AddedBy = file.AddedBy,
        DateAdded = DateTime.Now,
        PlanApprovalStageId = (PlanApprovalStageEnum)file.PlanApprovalStageId
      };
      if (!planApprovalFile.IsValid) throw new BusinessRuleViolation(planApprovalFile.Errors);
      SPFiles.UploadFile(file, out string sharePointLink);
      planApprovalFile.SharepointLink = sharePointLink;
      _approvalFileRepository.Insert(planApprovalFile);
      await _epmUnitOfWork.SaveChangesAsync();
    }

    public async Task UploadPlanApprovalReplacementFileAsync(DTO.PlanApprovalReplacementFile file)
    {
      if (file == null) throw new ArgumentException(nameof(file));
      BE.Review review = _reviewRepository.GetReview(file.ReviewId, true);
      if (review == null) throw new BusinessRuleViolation("Invalid review.");
      DTO.PlanApprovalFile approvalFile = GetPlanApprovalFile(file.ReviewId, file.PlanApprovalStageId);
      if (approvalFile == null) throw new BusinessRuleViolation("No file to replace.");
      if (!Enum.IsDefined(typeof(PlanApprovalStageEnum), file.PlanApprovalStageId)) throw new BusinessRuleViolation("Invalid approval.");

      var stage = (PlanApprovalStageEnum)file.PlanApprovalStageId;
      BE.Review currentReview = _reviewRepository.GetReview(review.ServiceNumber, review.ReviewPeriodId, false);
      if (currentReview == null) throw new BusinessRuleViolation("Cannot replace file. Invalid review.");

      switch (stage)
      {
        case PlanApprovalStageEnum.Plancreation:
          if (currentReview.ReviewStatusId > ReviewStatusEnum.Pendingmidtermsignature) throw new BusinessRuleViolation("You are no longer allowed to replace signed agreement because midterm review has been completed.");
          break;
        case PlanApprovalStageEnum.Midterm:
          if (currentReview.ReviewStatusId > ReviewStatusEnum.Pendingfinalsignature) throw new BusinessRuleViolation("You are no longer allowed to replace signed midterm review because final review has been completed.");
          break;
        case PlanApprovalStageEnum.Finalreview:
          if (currentReview.ReviewStatusId > ReviewStatusEnum.Pendingmoderationsignature) throw new BusinessRuleViolation("You are no longer allowed to replace signed final review because moderation has been completed.");
          break;
        case PlanApprovalStageEnum.Moderation:
          BE.ReviewPeriod reviewPeriod = _periodRepository.Queryable().FirstOrDefault(p => p.ReviewPeriodId == review.ReviewPeriodId);
          if (reviewPeriod == null) throw new BusinessRuleViolation("Invalid financial year.");
          if (!reviewPeriod.Active) throw new BusinessRuleViolation("You are not allowed to upload signed moderated final review when the financial year has been closed.");
          break;
        default:
          throw new BusinessRuleViolation("Invalid approval");
      }

      BE.PlanApprovalFile fileToReplace = _approvalFileRepository.Queryable().FirstOrDefault(f => f.PlanApprovalFileId == file.PlanApprovalFileId);
      if (fileToReplace == null) throw new BusinessRuleViolation("Could not find the file to be replaced.");
      SPFiles.DeleteFile(fileToReplace.SharepointLink);
      approvalFile.FileBase64 = file.FileBase64;
      approvalFile.FileName = file.FileName;
      SPFiles.UploadFile(approvalFile, out string sharePointUrl);
      fileToReplace.FileName = file.FileName;
      fileToReplace.AddedBy = file.AddedBy;
      fileToReplace.DateAdded = DateTime.Now;
      fileToReplace.SharepointLink = sharePointUrl;

      _approvalFileRepository.Update(fileToReplace);
      await _epmUnitOfWork.SaveChangesAsync();
      if (stage == PlanApprovalStageEnum.Plancreation || stage == PlanApprovalStageEnum.Midterm)
      {
        await SyncTheUpdatedPlanWithPlanApprovalAsync(fileToReplace, currentReview);
      }
      else
      {
        await SyncWithStagePlanAsync(fileToReplace, currentReview);
      }
    }

    private async Task SyncTheUpdatedPlanWithPlanApprovalAsync(BE.PlanApprovalFile fileToReplace, BE.Review currentReview)
    {
      BE.PlanApprovalFile planApprovalFile = null;
      if (fileToReplace.PlanApprovalStageId == PlanApprovalStageEnum.Plancreation && fileToReplace.ReviewId == currentReview.ReviewId)
      {
        BE.Review lockedReview = _reviewRepository.Queryable()
          .OrderBy(r => r.ReviewId)
          .FirstOrDefault(r => r.ServiceNumber == currentReview.ServiceNumber && r.ReviewPeriodId == currentReview.ReviewPeriodId && r.IsLocked == true);
        if (lockedReview == null) return;

        planApprovalFile = _approvalFileRepository.Queryable()
        .FirstOrDefault(a => a.ReviewId == lockedReview.ReviewId && a.PlanApprovalStageId == fileToReplace.PlanApprovalStageId);
      }
      else
      {
        planApprovalFile = _approvalFileRepository.Queryable()
        .FirstOrDefault(a => a.ReviewId == currentReview.ReviewId && a.PlanApprovalStageId == fileToReplace.PlanApprovalStageId);
      }

      if (planApprovalFile == null) return;

      planApprovalFile.FileName = fileToReplace.FileName;
      planApprovalFile.AddedBy = fileToReplace.AddedBy;
      planApprovalFile.DateAdded = fileToReplace.DateAdded;
      planApprovalFile.SharepointLink = fileToReplace.SharepointLink;
      _approvalFileRepository.Update(planApprovalFile);
      await _epmUnitOfWork.SaveChangesAsync();
    }

    private async Task SyncWithStagePlanAsync(BE.PlanApprovalFile fileToReplaceWith, BE.Review currentReview)
    {
      BE.Review lockedReview = null;
      switch (fileToReplaceWith.PlanApprovalStageId)
      {
        case PlanApprovalStageEnum.Finalreview:
          lockedReview = _reviewRepository.Queryable()
         .OrderBy(r => r.ReviewId)
         .FirstOrDefault(r => r.ServiceNumber == currentReview.ServiceNumber && r.ReviewPeriodId == currentReview.ReviewPeriodId && r.IsLocked == true && r.ReviewStatusId == ReviewStatusEnum.Pendingmoderation);
          break;
        case PlanApprovalStageEnum.Moderation:
          lockedReview = _reviewRepository.Queryable()
        .OrderBy(r => r.ReviewId)
        .FirstOrDefault(r => r.ServiceNumber == currentReview.ServiceNumber && r.ReviewPeriodId == currentReview.ReviewPeriodId && r.IsLocked == true && r.ReviewStatusId == ReviewStatusEnum.Complete);
          break;
      }

      if (lockedReview == null) return;

      BE.PlanApprovalFile planApprovalFile = _approvalFileRepository.Queryable()
      .FirstOrDefault(a => a.ReviewId == lockedReview.ReviewId && a.PlanApprovalStageId == fileToReplaceWith.PlanApprovalStageId);

      if (planApprovalFile == null) return;

      planApprovalFile.FileName = fileToReplaceWith.FileName;
      planApprovalFile.AddedBy = fileToReplaceWith.AddedBy;
      planApprovalFile.DateAdded = fileToReplaceWith.DateAdded;
      planApprovalFile.SharepointLink = fileToReplaceWith.SharepointLink;
      _approvalFileRepository.Update(planApprovalFile);
      await _epmUnitOfWork.SaveChangesAsync();
    }

    public DTO.PlanApprovalFile GetPlanApprovalFile(int reviewId, int planApprovalStageId)
    {
      if (!Enum.IsDefined(typeof(PlanApprovalStageEnum), planApprovalStageId)) throw new BusinessRuleViolation("Invalid review stage.");
      var approvalStage = (PlanApprovalStageEnum)planApprovalStageId;
      BE.PlanApprovalFile planApprovalFile = _approvalFileRepository.Queryable().FirstOrDefault(p => p.ReviewId == reviewId && p.PlanApprovalStageId == approvalStage);
      if (planApprovalFile == null) return null;
      BE.Drl.DrlEmployee employee = _employeeRepository.GetByServiceNumber(planApprovalFile.AddedBy);
      return new DTO.PlanApprovalFile
      {
        AddedByFullName = employee != null ? $"{Helper.ToPascalCase(employee.FirstName)} {Helper.ToPascalCase(employee.Surname)}"
        : String.Empty,
        AddedBy = planApprovalFile.AddedBy,
        FileName = planApprovalFile.FileName,
        DateAdded = planApprovalFile.DateAdded,
        ReviewId = planApprovalFile.ReviewId,
        PlanApprovalStageId = (int)planApprovalFile.PlanApprovalStageId,
        PlanApprovalFileId = planApprovalFile.PlanApprovalFileId
      };
    }
    public DTO.PlanApprovalFile DownloadPlanApprovalFile(int reviewId, int planApprovalStageId)
    {
      if (!Enum.IsDefined(typeof(PlanApprovalStageEnum), planApprovalStageId)) throw new BusinessRuleViolation("Invalid review stage.");
      var approvalStage = (PlanApprovalStageEnum)planApprovalStageId;
      BE.PlanApprovalFile planApprovalFile = _approvalFileRepository.Queryable().FirstOrDefault(p => p.ReviewId == reviewId && p.PlanApprovalStageId == approvalStage);
      if (planApprovalFile == null) return null;
      BE.Drl.DrlEmployee employee = _employeeRepository.GetByServiceNumber(planApprovalFile.AddedBy);
      byte[] sharePointFile = SPFiles.DownloadFile(planApprovalFile.SharepointLink);
      return new DTO.PlanApprovalFile
      {
        AddedByFullName = employee != null ? $"{Helper.ToPascalCase(employee.FirstName)} {Helper.ToPascalCase(employee.Surname)}"
        : String.Empty,
        AddedBy = planApprovalFile.AddedBy,
        FileName = planApprovalFile.FileName,
        DateAdded = planApprovalFile.DateAdded,
        ReviewId = planApprovalFile.ReviewId,
        PlanApprovalStageId = (int)planApprovalFile.PlanApprovalStageId,
        FileBase64 = Convert.ToBase64String(sharePointFile)
      };
    }

    public void SaveLink(DTO.ReviewFileUploadLink link)
    {
      if (link == null) throw new ArgumentNullException("link should not be empty.");
      if (!Enum.IsDefined(typeof(BE.ReviewFileTypeEnum), link.ReviewFileTypeId)) throw new BusinessRuleViolation("Invalid link type.");

      BE.ReviewFileUploadLink reviewFileUploadLink = _linkRepository.Queryable().FirstOrDefault(l => l.ReviewFileUploadLinkId == link.ReviewFileUploadLinkId);
      if (reviewFileUploadLink == null)
      {
        reviewFileUploadLink = new BE.ReviewFileUploadLink
        {
          DateAdded = DateTime.Now,
          ReviewId = link.ReviewId
        };
      }

      reviewFileUploadLink.Title = link.Title;
      reviewFileUploadLink.Link = link.Link;
      reviewFileUploadLink.AddedBy = link.AddedBy;
      reviewFileUploadLink.ReviewFileTypeId = (BE.ReviewFileTypeEnum)link.ReviewFileTypeId;

      if (!reviewFileUploadLink.IsValid) throw new BusinessRuleViolation(reviewFileUploadLink.Errors);

      if (reviewFileUploadLink.ReviewFileUploadLinkId == 0)
      {
        _linkRepository.Insert(reviewFileUploadLink);
      }
      else
      {
        _linkRepository.Update(reviewFileUploadLink);
      }
      _epmUnitOfWork.SaveChanges();
    }

    public void DeleteLink(int reviewFileUploadLinkId)
    {
      _linkRepository.Delete(reviewFileUploadLinkId);
      _epmUnitOfWork.SaveChanges();
    }
    public IEnumerable<DTO.ReviewFileUploadLink> GetFileLinks(int reviewId)
    {
      return _linkRepository.Queryable().Where(l => l.ReviewId == reviewId)
        .Select(x => new DTO.ReviewFileUploadLink
        {
          ReviewFileUploadLinkId = x.ReviewFileUploadLinkId,
          ReviewId = x.ReviewId,
          ReviewFileTypeId = (int)x.ReviewFileTypeId,
          Title = x.Title,
          Link = x.Link,
          AddedBy = x.AddedBy,
          DateAdded = x.DateAdded
        })
        .ToList();
    }
  }
}
