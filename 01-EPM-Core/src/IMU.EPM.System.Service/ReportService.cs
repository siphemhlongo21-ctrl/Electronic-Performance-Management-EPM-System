using IMU.EPM.System.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.text.api;
using System.IO;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.Data.Repositories;
namespace IMU.EPM.System.Service
{
  public class ReportService : IReportService
  {
    private readonly IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> _kpaRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewIndicator> _kpiRepository;
    private readonly IEpmRepositoryAsync<BE.Review> _reviewRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewObjective> _reviewObjectiveRepository;
    private readonly IDrlRepositoryAsync<DrlEmployee> _drlEmployeeRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewPeriod> _periodRepository;
    private readonly IEpmRepositoryAsync<BE.Competency> _competencyRepository;
    private readonly IEpmRepositoryAsync<BE.ReviewLearningPlan> _learningPlanRepository;

    private Font _titleFont = FontFactory.GetFont(FontFactory.HELVETICA, 7, Font.BOLD);
    private Font _dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 6, Font.NORMAL);
    private const float _tableSpacing = 12f;
    private const string _shortDateFormat = "dd-MM-yyyy";
    public ReportService(
      IEpmRepositoryAsync<BE.ReviewKeyPerformanceArea> kpaRepository
      , IEpmRepositoryAsync<BE.Review> reviewRepository
      , IEpmRepositoryAsync<BE.ReviewIndicator> kpiRepository
      , IEpmRepositoryAsync<BE.ReviewObjective> reviewObjectiveRepository
      , IDrlRepositoryAsync<DrlEmployee> drlEmployeeRepository
      , IEpmRepositoryAsync<BE.ReviewPeriod> periodRepository
      , IEpmRepositoryAsync<BE.Competency> competencyRepository
      , IEpmRepositoryAsync<BE.ReviewLearningPlan> learningPlanRepository)
    {
      _kpaRepository = kpaRepository;
      _reviewRepository = reviewRepository;
      _kpiRepository = kpiRepository;
      _reviewObjectiveRepository = reviewObjectiveRepository;
      _drlEmployeeRepository = drlEmployeeRepository;
      _periodRepository = periodRepository;
      _competencyRepository = competencyRepository;
      _learningPlanRepository = learningPlanRepository;
    }
    public byte[] FinalScoreSumaryReport(int reviewId)
    {
      BE.Review review = _reviewRepository.Find(reviewId);
      if (review == null) throw new BusinessRuleViolation("The review does not exists");

      var document = new Document();
      var memoryStream = new MemoryStream();
      var pdfWriter = PdfWriter.GetInstance(document, memoryStream);
      document.Open();

      PdfPTable headingTable = GetHeadingTable(reviewId);
      document.Add(headingTable);

      PdfPTable kpaTable = BuildKpaTable(review);
      document.Add(kpaTable);

      document.Close();
      return memoryStream.ToArray();
    }

    private PdfPTable BuidSignatureTable(BE.Review review)
    {
      var dataTable = new PdfPTable(2)
      {
        SpacingAfter = _tableSpacing
      };
      var widths = new float[] { 90, 90 };
      dataTable.SetTotalWidth(widths);

      DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(review.ServiceNumber);

      if (employee != null)
      {
        dataTable.AddCell(new Phrase("Employee Signature: " + Helper.ToPascalCase(employee.FirstName) + " " + Helper.ToPascalCase(employee.Surname), _titleFont));
        dataTable.AddCell(new Phrase("", _dataFont));
      }

      DrlEmployee manager = _drlEmployeeRepository.GetByServiceNumber(review.ManagerServiceNumber);
      if (manager != null)
      {
        dataTable.AddCell(new Phrase("Supervisor/Manager Signature: " + Helper.ToPascalCase(manager.FirstName) + " " + Helper.ToPascalCase(manager.Surname), _titleFont));
        dataTable.AddCell(new Phrase("", _dataFont));
      }

      return dataTable;
    }
    private PdfPTable GetHeadingTable(int reviewId)
    {
      var dataTable = new PdfPTable(2)
      {
        SpacingAfter = _tableSpacing
      };
      var widths = new float[] { 90, 90 };
      dataTable.SetTotalWidth(widths);

      BE.Review review = _reviewRepository.Find(reviewId);
      if (review == null) return null;

      BE.ReviewPeriod period = _periodRepository.Queryable().FirstOrDefault(p => p.ReviewPeriodId == review.ReviewPeriodId);

      DrlEmployee employee = _drlEmployeeRepository.GetByServiceNumber(review.ServiceNumber);


      if (employee != null)
      {
        dataTable.AddCell(new Phrase("Name:", _titleFont));
        dataTable.AddCell(new Phrase(Helper.ToPascalCase(employee.FirstName) + " " + Helper.ToPascalCase(employee.Surname), _dataFont));
        dataTable.AddCell(new Phrase("Financial Year:", _titleFont));
        dataTable.AddCell(new Phrase(period.Period, _dataFont));
        dataTable.AddCell(new Phrase("Print Date:", _titleFont));
        dataTable.AddCell(new Phrase(DateTime.Now.ToShortDateString(), _dataFont));
      }

      return dataTable;
    }

    private PdfPTable GetObjectivesTable(int reviewId)
    {
      var dataTable = new PdfPTable(2);
      dataTable.SpacingAfter = _tableSpacing;
      PdfPCell tableTitleCell = new PdfPCell(new Phrase("Objectives", _titleFont))
      {
        BackgroundColor = BaseColor.LIGHT_GRAY,
        Colspan = 2
      };
      dataTable.AddCell(tableTitleCell);

      BE.ReviewObjective objective = _reviewObjectiveRepository.Queryable().FirstOrDefault(o => o.ReviewId == reviewId);
      if (objective != null)
      {
        dataTable.AddCell(new Phrase("Department Objectives", _titleFont));
        dataTable.AddCell(new Phrase(objective.DepartmentObjective, _dataFont));
        dataTable.AddCell(new Phrase("Job Objectives", _titleFont));
        dataTable.AddCell(new Phrase(objective.JobObjective, _dataFont));
      }
      return dataTable;
    }
      

    private PdfPTable BuildKpaTable(BE.Review review)
    {
      int numberOfColumns = GetNumberOfColumnsForKpaTable(review);
      var dataTable = new PdfPTable(numberOfColumns);
      dataTable.SpacingAfter = _tableSpacing;
      AddKpaTableColumnHeading(dataTable, numberOfColumns);
      AddKpaData(dataTable, review, numberOfColumns);
      return dataTable;
    }

    private void AddKpaData(PdfPTable dataTable, BE.Review review, int numberofColumns)
    {
      List<BE.ReviewKeyPerformanceArea> kpas = _kpaRepository
       .Include(k => k.ReviewIndicators)
       .Where(k => k.ReviewId == review.ReviewId).ToList();
      decimal totalMtaWeightedScore = 0;
      decimal totalFinalWeightedScore = 0;
      kpas.ForEach(kpa =>
      {
        dataTable.AddCell(new Phrase(kpa.KeyPerformanceArea, _dataFont));
        dataTable.AddCell(new Phrase(kpa.Weighting != null ? kpa.Weighting.ToString() : "0", _dataFont));
        dataTable.AddCell(BuildKpiTable(kpa.ReviewIndicators.ToList(), review, out decimal mtaWeightedScore, out decimal finalWeightedScore));
        totalMtaWeightedScore += mtaWeightedScore;
        totalFinalWeightedScore += finalWeightedScore;
        if (numberofColumns > 3)
        {
          dataTable.AddCell(new Phrase(kpa.ManagerComment, _dataFont));
        }

        if (numberofColumns > 4)
        {
          dataTable.AddCell(new Phrase(kpa.ModeratorComment, _dataFont));
        }
      });
      dataTable.AddCell(new Phrase("Total:", _titleFont));
      int kpaWeightingTotal = kpas.Where(k => k.Weighting.HasValue).Select(k => k.Weighting.Value).Sum();
      dataTable.AddCell(new Phrase(kpaWeightingTotal.ToString(), _titleFont));
      if(review.ReviewStatusId < BE.ReviewStatusEnum.Pendingmidtermreview)
      {
        dataTable.AddCell(new Phrase());
      }
      else if (review.ReviewStatusId == BE.ReviewStatusEnum.Pendingmidtermreview && review.IsLocked)
      {
        dataTable.AddCell(new Phrase());
      }
      else if (review.ReviewStatusId == BE.ReviewStatusEnum.Pendingfinalreview && review.IsLocked)
      {
        dataTable.AddCell(new Phrase($"MTA Score: {totalMtaWeightedScore}", _titleFont));
      }
      else if(review.ReviewStatusId > BE.ReviewStatusEnum.Pendingapproval && review.ReviewStatusId < BE.ReviewStatusEnum.Pendingfinalreview)
      {
        dataTable.AddCell(new Phrase($"MTA Score: {totalMtaWeightedScore}", _titleFont));
      }
      else
      {
        dataTable.AddCell(new Phrase($"MTA Score: {totalMtaWeightedScore}    Final Score: {totalFinalWeightedScore}", _titleFont));
      }
      if (numberofColumns > 3) dataTable.AddCell(new Phrase());
      if (numberofColumns > 4) dataTable.AddCell(new Phrase());
    }

    private void BuildKpiTotalRow(PdfPTable indicatorTable, int numberOfColumns, List<BE.ReviewIndicator> kpis)
    {      
      int totalWeightings = 0;
      int totalMidtermScore = 0;
      int totalFinalScore = 0;
      decimal totalMidtemWeightedScore = 0;
      decimal totalFinalweightedScore = 0;
      foreach (BE.ReviewIndicator kpi in kpis)
      {
        totalWeightings += kpi.Weighting;
        if (kpi.MidTermScore.HasValue) totalMidtermScore += kpi.MidTermScore.Value;
        if (kpi.MidTermWeightedScore.HasValue) totalMidtemWeightedScore += kpi.MidTermWeightedScore.Value;
        if (kpi.FinalScore.HasValue) totalFinalScore += kpi.FinalScore.Value;
        if (kpi.FinalWeightedScore.HasValue) totalFinalweightedScore += kpi.FinalWeightedScore.Value;
      }
      indicatorTable.AddCell(new Phrase("Total:", _titleFont));
      indicatorTable.AddCell(new Phrase(totalWeightings.ToString(), _titleFont));
      if (numberOfColumns >= 4)
      {
        indicatorTable.AddCell(new Phrase(totalMidtermScore.ToString(), _titleFont));
        indicatorTable.AddCell(new Phrase(totalMidtemWeightedScore.ToString(), _titleFont));
      }
      if (numberOfColumns == 6)
      {
        indicatorTable.AddCell(new Phrase(totalFinalScore.ToString(), _titleFont));
        indicatorTable.AddCell(new Phrase(totalFinalweightedScore.ToString(), _titleFont));
      }
    }

    private PdfPTable BuildKpiTable(List<BE.ReviewIndicator> kpis, BE.Review review, out decimal totalMtaWeightedScore, out decimal totalFinalWeightedScore)
    {
      totalMtaWeightedScore = 0;
      totalFinalWeightedScore = 0;
      int numberOfColumns = GetNumberOfColumnsForKpiTable(review);
      var indicatorTable = new PdfPTable(numberOfColumns);
      AddKpiHeader(indicatorTable, review, numberOfColumns);

      foreach (BE.ReviewIndicator kpi in kpis)
      {
        indicatorTable.AddCell(new Phrase(kpi.Indicator, _dataFont));
        indicatorTable.AddCell(new Phrase(kpi.Weighting.ToString(), _dataFont));
        if (numberOfColumns >= 4)
        {
          indicatorTable.AddCell(new Phrase(kpi.MidTermScore.HasValue ? kpi.MidTermScore.Value.ToString() : null, _dataFont));
          indicatorTable.AddCell(new Phrase(kpi.MidTermWeightedScore.HasValue ? kpi.MidTermWeightedScore.Value.ToString() : null, _dataFont));
          totalMtaWeightedScore += kpi.MidTermWeightedScore ?? 0;
        }
        if (numberOfColumns == 6)
        {
          totalFinalWeightedScore += kpi.FinalWeightedScore ?? 0;
          indicatorTable.AddCell(new Phrase(kpi.FinalScore.HasValue ? kpi.FinalScore.Value.ToString() : null, _dataFont));
          indicatorTable.AddCell(new Phrase(kpi.FinalWeightedScore.HasValue ? kpi.FinalWeightedScore.Value.ToString() : null, _dataFont));
        }
      }
      BuildKpiTotalRow(indicatorTable, numberOfColumns, kpis);
      return indicatorTable;
    }

    private void AddKpaTableColumnHeading(PdfPTable kpaTable, int numberOfColumns)
    {
      PdfPCell tableTitleCell = new PdfPCell(new Phrase("KEY PERFORMANCE AREAS", _titleFont))
      {
        BackgroundColor = BaseColor.LIGHT_GRAY,
        Colspan = numberOfColumns
      };
      kpaTable.AddCell(tableTitleCell);
      kpaTable.AddCell(new Phrase("KEY PERFORMANCE AREA", _titleFont));
      kpaTable.AddCell(new Phrase("KPA Weighting", _titleFont));
      kpaTable.AddCell(new Phrase("KEY PERFORMANCE INDICATORS", _titleFont));
      switch (numberOfColumns)
      {
        case 3:
          kpaTable.SetWidths(new int[] { 12, 5, 31 });
          break;
        case 4:
          kpaTable.AddCell(new Phrase("MANAGER COMMENTS", _titleFont));
          kpaTable.SetWidths(new int[] { 12, 5, 33, 8 });
          break;
        case 5:
          kpaTable.AddCell(new Phrase("MANAGER COMMENTS", _titleFont));
          kpaTable.AddCell(new Phrase("MODERATOR COMMENTS", _titleFont));
          kpaTable.SetWidths(new int[] { 12, 5, 35, 8, 8 });
          break;
      }
    }

    private int GetNumberOfColumnsForKpaTable(BE.Review review)
    {
      int numberOfColumns = 3;
      BE.ReviewStatusEnum reviewStatus = review.ReviewStatusId;
      if (reviewStatus > BE.ReviewStatusEnum.Pendingapproval && reviewStatus <= BE.ReviewStatusEnum.Pendingfinalreview && !review.IsLocked
       || reviewStatus == BE.ReviewStatusEnum.Pendingfinalreview && review.IsLocked)
      {
        numberOfColumns = 4;
      }
      else if (reviewStatus > BE.ReviewStatusEnum.Pendingfinalsignature)
      {
        numberOfColumns = 5;
      }

      return numberOfColumns;
    }

    private void AddKpiHeader(PdfPTable indicatorTable, BE.Review review, int numberOfColumns)
    {      
      indicatorTable.AddCell(new Phrase("PERFORMANCE INDICATOR", _titleFont));
      indicatorTable.AddCell(new Phrase("WEIGHTING", _titleFont));
      if (numberOfColumns == 4)
      {
        indicatorTable.AddCell(new Phrase("MIDTERM SCORE", _titleFont));
        indicatorTable.AddCell(new Phrase("MIDTERM WEIGHTED SCORE", _titleFont));
      }
      else if (numberOfColumns == 6)
      {
        indicatorTable.AddCell(new Phrase("MIDTERM SCORE", _titleFont));
        indicatorTable.AddCell(new Phrase("MIDTERM WEIGHTED SCORE", _titleFont));
        indicatorTable.AddCell(new Phrase("FINAL SCORE", _titleFont));
        indicatorTable.AddCell(new Phrase("FINAL WEIGHTED SCORE", _titleFont));
      }
    }
    private int GetNumberOfColumnsForKpiTable(BE.Review review)
    {
      int numberOfColumns = 2;
      BE.ReviewStatusEnum reviewStatus = review.ReviewStatusId;
      if (reviewStatus > BE.ReviewStatusEnum.Pendingapproval && reviewStatus < BE.ReviewStatusEnum.Pendingfinalreview && !review.IsLocked
       || reviewStatus == BE.ReviewStatusEnum.Pendingfinalreview && review.IsLocked)
      {
        numberOfColumns = 4;
      }
      else if (reviewStatus > BE.ReviewStatusEnum.Pendingmidtermsignature)
      {
        numberOfColumns = 6;
      }

      return numberOfColumns;
    }

    private PdfPTable GetCompitencyTable(int reviewId)
    {
      var dataTable = new PdfPTable(3)
      {
        SpacingAfter = _tableSpacing
      };
      var tableTitleCell = new PdfPCell(new Phrase("COMPETENCIES", _titleFont))
      {
        BackgroundColor = BaseColor.LIGHT_GRAY,
        Colspan = 3
      };
      dataTable.AddCell(tableTitleCell);
      dataTable.AddCell(new Phrase("COMPETENCY / INDICATORS", _titleFont));
      dataTable.AddCell(new Phrase("PERFORMANCE STANDARD", _titleFont));
      dataTable.AddCell(new Phrase("REMARK", _titleFont));

      List<BE.Competency> compitencies = _competencyRepository.GetCompitencies(reviewId).ToList();

      compitencies.ForEach(compitency =>
      {
        dataTable.AddCell(new Phrase(compitency.ReviewCompetency, _dataFont));
        dataTable.AddCell(new Phrase(compitency.PerformanceStandard, _dataFont));
        dataTable.AddCell(new Phrase(compitency.Remark, _dataFont));
      });

      return dataTable;
    }

    private PdfPTable GetLearningPlanTable(int reviewId)
    {
      var dataTable = new PdfPTable(7);
      dataTable.SpacingAfter = _tableSpacing;
      PdfPCell tableTitleCell = new PdfPCell(new Phrase("LEARNING PLAN", _titleFont))
      {
        BackgroundColor = BaseColor.LIGHT_GRAY,
        Colspan = 7
      };
      dataTable.AddCell(tableTitleCell);
      dataTable.AddCell(new Phrase("SKILLS / PERFORMANCE GAP", _titleFont));
      dataTable.AddCell(new Phrase("OUTCOME EXPECTED", _titleFont));
      dataTable.AddCell(new Phrase("TRAINING / DEVELOPMENT", _titleFont));
      dataTable.AddCell(new Phrase("DELIVERY MODE", _titleFont));
      dataTable.AddCell(new Phrase("DATES", _titleFont));
      dataTable.AddCell(new Phrase("OPPORTUNITIES", _titleFont));
      dataTable.AddCell(new Phrase("SUPPORT PERSON", _titleFont));

      List<BE.ReviewLearningPlan> plans = _learningPlanRepository.GetLearningPlans(reviewId).ToList();

      plans.ForEach(plan =>
      {
        dataTable.AddCell(new Phrase(plan.SkillsPerformanceGap, _dataFont));
        dataTable.AddCell(new Phrase(plan.OutcomeExpected, _dataFont));
        dataTable.AddCell(new Phrase(plan.TrainingDevelopmentActivity, _dataFont));
        dataTable.AddCell(new Phrase(plan.ModeOfDelivery, _dataFont));
        dataTable.AddCell(new Phrase($"{plan.StartDate.ToShortDateString()} TO {plan.EndDate.ToShortDateString()}", _dataFont));
        dataTable.AddCell(new Phrase(plan.OpportunityCreated, _dataFont));
        dataTable.AddCell(new Phrase(plan.SupportPerson, _dataFont));
      });

      return dataTable;
    }

    public byte[] FullReport(int reviewId)
    {
      BE.Review review = _reviewRepository.Find(reviewId);
      if (review == null) throw new BusinessRuleViolation("The review does not exists");

      var document = new Document();
      var memoryStream = new MemoryStream();
      var pdfWriter = PdfWriter.GetInstance(document, memoryStream);
      document.Open();

      PdfPTable headingTable = GetHeadingTable(reviewId);
      document.Add(headingTable);

      PdfPTable objectivesTable = GetObjectivesTable(reviewId);
      document.Add(objectivesTable);

      PdfPTable kpaTable = BuildKpaTable(review);
      document.Add(kpaTable);

      PdfPTable compitencyTable = GetCompitencyTable(reviewId);
      document.Add(compitencyTable);

      PdfPTable learningPlanTable = GetLearningPlanTable(reviewId);
      document.Add(learningPlanTable);

      PdfPTable signatureTable = BuidSignatureTable(review);
      document.Add(signatureTable);

      document.Close();
      return memoryStream.ToArray();
    }
  }
}
