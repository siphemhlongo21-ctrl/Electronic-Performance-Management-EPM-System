namespace IMU.EPM.System.Data.Migrations
{
    using System;
    using global::System.Data.Entity;
    using global::System.Data.Entity.Migrations;
    using global::System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<IMU.EPM.System.Data.EpmIdentityContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
        }

        protected override void Seed(IMU.EPM.System.Data.EpmIdentityContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method 
            //  to avoid creating duplicate seed data.

      
        }
    }
}
