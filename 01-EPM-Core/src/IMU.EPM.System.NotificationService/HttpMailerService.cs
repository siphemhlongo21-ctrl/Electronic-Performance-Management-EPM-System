using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.NotificationService
{
  public class HttpMailerService
  {
    private readonly HttpClient _httpClient;
    private readonly string _mailerServiceSendBulkUrl;
    public HttpMailerService()
    {
      _httpClient = new HttpClient();
      _mailerServiceSendBulkUrl = ConfigurationManager.AppSettings["MessangerApiSendBulkEmailUrl"];
    }
    public void Send(BE.NotificationDto notification)
    {     
      _httpClient.DefaultRequestHeaders.Clear();
      _httpClient.DefaultRequestHeaders
      .Accept
      .Add(new MediaTypeWithQualityHeaderValue("application/json"));

      var jsonData = JsonConvert.SerializeObject(notification);
      var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
      var response = _httpClient.PostAsync(_mailerServiceSendBulkUrl, content).Result;
      response.EnsureSuccessStatusCode();
    }

    public void SendBulk(BE.BulkNotification notifications)
    {
      _httpClient.DefaultRequestHeaders.Clear();
      _httpClient.DefaultRequestHeaders
      .Accept
      .Add(new MediaTypeWithQualityHeaderValue("application/json"));

      var jsonData = JsonConvert.SerializeObject(notifications);
      var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
      var response = _httpClient.PostAsync(_mailerServiceSendBulkUrl, content).Result;
      response.EnsureSuccessStatusCode();
    }

  }
}
