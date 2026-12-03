using IMU.EPM.System.BE.Bpm;
using IMU.EPM.System.BE.Interfaces;
using Repository.Pattern.Ef6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Threading.Tasks;

namespace IMU.EPM.System.Data
{
  public class BpmDataContext : DataContext, IDataContextBpmAsync
  {
    public BpmDataContext()
      : base("BpmDatabase")
    {
      
    }

    protected override void OnModelCreating(global::System.Data.Entity.DbModelBuilder modelBuilder)
    {
      modelBuilder.Entity<BpmEmployee>().ToTable("EMPLOYEES");
      modelBuilder.Entity<BpmEmployee>().Property(p => p.UserId).HasColumnName("USERID").IsOptional();
      modelBuilder.Entity<BpmEmployee>().Property(p => p.ServiceNumber).HasColumnName("SERVICENO");
      modelBuilder.Entity<BpmEmployee>().Property(p => p.FirstName).HasColumnName("FIRSTNAME").IsOptional();
      modelBuilder.Entity<BpmEmployee>().Property(p => p.SecondName).HasColumnName("SECONDNAME").IsOptional();
      modelBuilder.Entity<BpmEmployee>().Property(p => p.Surname).HasColumnName("SURNAME").IsOptional();
      modelBuilder.Entity<BpmEmployee>().Property(p => p.ReportsToPostId).HasColumnName("REPORTSTO_POST_ID").IsOptional();
      modelBuilder.Entity<BpmEmployee>().Property(p => p.ManagerServiceNumber).HasColumnName("MANGSERVNO").IsOptional();
      modelBuilder.Entity<BpmEmployee>().Property(p => p.IsManager).HasColumnName("IsManager").IsOptional();
    }

    public DbSet<BpmEmployee> Employees { get; set; }
  }
}
