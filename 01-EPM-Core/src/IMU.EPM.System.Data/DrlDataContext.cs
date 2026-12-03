using IMU.EPM.System.BE;
using IMU.EPM.System.BE.Drl;
using IMU.EPM.System.BE.Interfaces;
using Repository.Pattern.DataContext;
using Repository.Pattern.Ef6;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class DrlDataContext : DataContext, IDataContextDrlAsync
  {
    public DrlDataContext()
      : base("DrlDatabase")
    {

    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
      modelBuilder.Entity<DrlEmployee>().ToTable("UST_EMPLOYEEDETAILSOPERATIONAL");
      modelBuilder.Entity<DrlEmployee>().Property(p => p.UserId).HasColumnName("UserID");
      modelBuilder.Entity<DrlEmployee>().Property(p => p.ServiceNumber).HasColumnName("EmployeeNo");
      modelBuilder.Entity<DrlEmployee>().Property(p => p.FirstName).HasColumnName("FirstName").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.SecondName).HasColumnName("SecondName").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.Surname).HasColumnName("Surname").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.DisplayName).HasColumnName("KnownAs").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.IsManager).HasColumnName("ISManager").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.IsActive).HasColumnName("IsActive").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.ManagerServiceNumber).HasColumnName("ManagerServiceNoOperational").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.TaskGrade).HasColumnName("Post_grade").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.Department).HasColumnName("DeptDescription").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.Designation).HasColumnName("Designation").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.Email).HasColumnName("Email").IsOptional();
      modelBuilder.Entity<DrlEmployee>().Property(p => p.DateEngaged).HasColumnName("DateEngaged").IsOptional();
      base.OnModelCreating(modelBuilder);
    }
    public DbSet<DrlEmployee> Employees { get; set; }
  }
}
