using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool.Data
{
  public class DrlDataContext: DbContext
  {
    public DrlDataContext():base("DrlDatabase")
    {

    }
    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Employee>().ToTable("UST_EMPLOYEEDETAILSOPERATIONAL");
      modelBuilder.Entity<Employee>().Property(p => p.UserId).HasColumnName("UserID");
      modelBuilder.Entity<Employee>().Property(p => p.ServiceNumber).HasColumnName("EmployeeNo");
      modelBuilder.Entity<Employee>().Property(p => p.FirstName).HasColumnName("FirstName").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.SecondName).HasColumnName("SecondName").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.Surname).HasColumnName("Surname").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.DisplayName).HasColumnName("KnownAs").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.IsManager).HasColumnName("ISManager").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.IsActive).HasColumnName("IsActive").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.ManagerServiceNumber).HasColumnName("ManagerServiceNoOperational").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.TaskGrade).HasColumnName("Post_grade").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.Department).HasColumnName("DeptDescription").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.Designation).HasColumnName("Designation").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.Email).HasColumnName("Email").IsOptional();
      modelBuilder.Entity<Employee>().Property(p => p.DateEngaged).HasColumnName("DateEngaged").IsOptional();
      base.OnModelCreating(modelBuilder);
    }
    public DbSet<Employee> Employees { get; set; }

  }
}