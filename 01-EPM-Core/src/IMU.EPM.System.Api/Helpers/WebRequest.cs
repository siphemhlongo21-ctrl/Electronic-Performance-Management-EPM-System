using IMU.EPM.System.Api.Models;
using IMU.Locomotion.Api.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IMU.EPM.System.Api.Helpers
{
  public class WebRequest
  {
    private readonly HttpClient _httpClient;
    private readonly string _url;
    private static WebRequest _instance;
    public static WebRequest Instance
    {
      get
      {
        return _instance ?? new WebRequest();
      }
    }

    private WebRequest()
    {
      _httpClient = new HttpClient();
      _url = ConfigurationHelper.GetAppSetting("MessengerApiSendEmailUrl");
    }

    public async Task SendMailAsync(Mail mail)
    {
      if (!ValidMail(mail)) throw new ArgumentException($"Invalid ${nameof(mail)}");
      _httpClient.DefaultRequestHeaders.Clear();
      _httpClient.DefaultRequestHeaders
      .Accept
      .Add(new MediaTypeWithQualityHeaderValue("application/json"));

      var jsonData = JsonConvert.SerializeObject(mail);
      var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
      var response = await _httpClient.PostAsync(_url, content);
      response.EnsureSuccessStatusCode();
    }
    private bool ValidMail(Mail mailDto)
    {
      var valid = true;
      if (mailDto == null) return false;
      if (mailDto.Email == null) return false;

      Email mail = mailDto.Email;
      if (mail.To.Count() == 0) valid = false;

      if (String.IsNullOrWhiteSpace(mail.From)) valid = false;

      if (String.IsNullOrWhiteSpace(mail.Subject)) valid = false;

      if (String.IsNullOrWhiteSpace(mail.Body)) valid = false;

      return valid;
    }
  }
}