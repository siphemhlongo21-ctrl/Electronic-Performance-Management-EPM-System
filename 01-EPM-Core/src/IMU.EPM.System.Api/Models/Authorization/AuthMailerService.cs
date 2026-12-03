using IMU.EPM.System.Api.Helpers;
using Microsoft.AspNet.Identity;
using System.Threading.Tasks;
using System.Web;

namespace IMU.EPM.System.Api.Models.Authorization
{
  public class AuthMailerService : IIdentityMessageService
  {
    public async Task SendAsync(IdentityMessage message)
    {
      var mail = new Mail
      {
        Email = new Email
        {
          To = new string[] { message.Destination },
          From = ConfigurationHelper.GetAppSetting("NoReplyEmail"),
          Subject = message.Subject,
          Body = message.Body
        }
      };

      await WebRequest.Instance.SendMailAsync(mail);
    }
  }
}