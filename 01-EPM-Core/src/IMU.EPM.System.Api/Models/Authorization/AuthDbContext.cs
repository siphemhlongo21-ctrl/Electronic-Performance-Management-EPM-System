using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IMU.EPM.System.Api.Models.Authorization
{
  public class AuthDbContext : IdentityDbContext<AppUser>
  {
    public AuthDbContext() : base("Auth:EPMSystem")
    {

    }
  }
}