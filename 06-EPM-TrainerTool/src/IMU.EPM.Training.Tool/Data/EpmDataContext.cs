using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace IMU.EPM.Training.Tool.Data
{
  public class EpmDataContext : DbContext
  {

    public EpmDataContext() : base("EPMDataContext")
    {
      
    }

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Delegation>().ToTable("ReviewDelegation");
      modelBuilder.Entity<EpmUser>().ToTable("EpmUser");
      modelBuilder.Entity<ReviewPeriod>().ToTable("ReviewPeriod");
      modelBuilder.Entity<ReviewException>().ToTable("ReviewException");
      modelBuilder.Entity<ReviewExceptionType>().ToTable("ReviewExceptionType");
      base.OnModelCreating(modelBuilder);
    }
    public DbSet<EpmUser> EpmUsers { get; set; }
    public DbSet<Delegation> Delegations { get; set; }
    public DbSet<ReviewPeriod> ReviewPeriods { get; set; }
    public DbSet<ReviewDelegationType> ReviewDelegationTypes { get; set; }
    public DbSet<ReviewException> ReviewExceptions { get; set; }
    public DbSet<ReviewExceptionType> ReviewExceptionTypes { get; set; }
  }
}