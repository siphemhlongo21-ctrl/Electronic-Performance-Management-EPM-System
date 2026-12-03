using IMU.EPM.System.BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IMU.EPM.System.BE.Interfaces;
using System.Data.SqlClient;
using System.Data;

namespace IMU.EPM.System.Data.Repositories
{
    public static class ReviewRepository
    {
        public static Review GetReview(this IEpmRepositoryAsync<Review> repository, string serviceNumber, int periodId, bool includeLockedReviews)
        {
            Review review;
            if (includeLockedReviews)
            {
                review = repository.Queryable().FirstOrDefault(r => r.ServiceNumber == serviceNumber && r.ReviewPeriodId == periodId);
            }
            else
            {
                review = repository.Queryable().FirstOrDefault(r => r.ServiceNumber == serviceNumber && r.ReviewPeriodId == periodId && r.IsLocked == false);
            }

            return review;
        }

        public static Review GetReview(this IEpmRepositoryAsync<Review> repository, int reviewId, bool includeLockedReviews)
        {
            Review review;

            if (includeLockedReviews)
            {
                review = repository.Queryable().FirstOrDefault(r => r.ReviewId == reviewId);
            }
            else
            {
                review = repository.Queryable().FirstOrDefault(r => r.ReviewId == reviewId && r.IsLocked == false);
            }

            return review;
        }

        public static async Task CloneReviewAsync(this IEpmRepositoryAsync<Review> repository, int reviewId, int planApprovalStageId)
        {
            SqlParameter oldReviewIdParam = new SqlParameter
            {
                Value = reviewId,
                ParameterName = "@OldReviewId"
            };

            SqlParameter planApprovalStageIdParam = new SqlParameter
            {
                Value = planApprovalStageId,
                ParameterName = "@PlanApprovalStageId"
            };
            await repository.DataContextAsync.Context.Database.ExecuteSqlCommandAsync("pr_ClonePlan @OldReviewId, @PlanApprovalStageId", oldReviewIdParam, planApprovalStageIdParam);
        }

        public static async Task TransferReviewAsync(this IEpmRepositoryAsync<Review> repository, int reviewId, int reviewPeriodId, string addedByServiceNumber, List<BE.TransferPlan> employees)
        {
            SqlParameter ReviewIdParam = new SqlParameter
            {
                Value = reviewId,
                ParameterName = "@ReviewId"
            };

            SqlParameter reviewPeriodIdParam = new SqlParameter
            {
                Value = reviewPeriodId,
                ParameterName = "@ReviewPeriodId"
            };

            DataTable employeesTable = ToTransferTable(employees);
            SqlParameter TransferParam = new SqlParameter
            {
                Value = employeesTable,
                ParameterName = "@Transfer",
                SqlDbType = SqlDbType.Structured,
                TypeName = "dbo.PlanTransfer"
            };

            SqlParameter addedByParam = new SqlParameter
            {
                Value = addedByServiceNumber,
                ParameterName = "@AddedByServiceNumber"
            };

            await repository.DataContextAsync.Context.Database.ExecuteSqlCommandAsync("pr_TransferPlan @ReviewId, @ReviewPeriodId, @Transfer, @AddedByServiceNumber", ReviewIdParam, reviewPeriodIdParam, TransferParam, addedByParam);
        }

        public static async Task CopyPlanAsync(this IEpmRepositoryAsync<Review> repository, int reviewId, int reviewPeriodId, string serviceNumber, string managerServiceNumber, string addedByServiceNumber)
        {
            SqlParameter ReviewIdParam = new SqlParameter
            {
                Value = reviewId,
                ParameterName = "@ReviewId"
            };
            SqlParameter reviewPeriodIdParam = new SqlParameter
            {
                Value = reviewPeriodId,
                ParameterName = "@ReviewPeriodId"
            };
            SqlParameter serviceNumberParam = new SqlParameter
            {
                Value = serviceNumber,
                ParameterName = "@ServiceNumber"
            };
            SqlParameter managerServiceNumberParam = new SqlParameter
            {
                Value = managerServiceNumber,
                ParameterName = "@ManagerServiceNumber"
            };
            SqlParameter addedByParam = new SqlParameter
            {
                Value = addedByServiceNumber,
                ParameterName = "@AddedByServiceNumber"
            };
            await repository.DataContextAsync.Context.Database.ExecuteSqlCommandAsync("pr_CopyPlan @ReviewId, @ReviewPeriodId, @ServiceNumber, @ManagerServiceNumber, @AddedByServiceNumber", ReviewIdParam, reviewPeriodIdParam, serviceNumberParam, managerServiceNumberParam, addedByParam);
        }

        private static DataTable ToTransferTable(List<BE.TransferPlan> employees)
        {
            var transferTable = new DataTable();
            transferTable.Columns.Add("ServiceNumber");
            transferTable.Columns.Add("ManagerServiceNumber");

            employees.ForEach(employee =>
            {
                transferTable.Rows.Add(employee.ServiceNumber, employee.ManagerServiceNumber);
            });

            return transferTable;
        }
    }
}
