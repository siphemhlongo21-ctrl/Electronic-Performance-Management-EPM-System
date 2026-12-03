using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net.Http.Headers;
using IMU.EPM.System.BE.Interfaces;
using IMU.EPM.System.BE;
using IMU.EPM.System.Data.Repositories;
using System.Net.Mail;

namespace IMU.EPM.System.Service
{
  public class MailerService
  {
    private readonly HttpClient _httpClient;
    private readonly string _url;
        
    public MailerService()
    {
      _httpClient = new HttpClient();
      _url = ConfigurationManager.AppSettings["MessangerApiSendEmailUrl"];          
    }

    public async Task SendAsync( MailDto mail)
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

    private bool ValidMail(MailDto mailDto)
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

    public bool ValidEmail(string emailAddress)
    {
      var valid = true;

      try
      {
        var mailAddress = new MailAddress(emailAddress);
      }
      catch (Exception)
      {
        valid = false;
      }
      return valid;
    }
  }
  public class EmailDetails
  {
    public BE.Drl.DrlEmployee Employee { get; set; }
    public BE.Drl.DrlEmployee Manager { get; set; }
    public ReviewPeriod Period { get; set; }
  }
  public class Email
  {
    
    public IEnumerable<string> To { get; set; }
    public string From { get; set; }
    public IEnumerable<string> Cc{ get; set; }
    public IEnumerable<string> Bcc { get; set; }
    public string Subject { get; set; }
    public string Body { get; set; }
    public List<BE.Attachment> Attachments { get; set; }   
  }
  public class MailDto
  {
    public int ApplicationId
    {
      get {  return Int32.Parse(ConfigurationManager.AppSettings["ApplicationId"]); }
    }
    public Email Email { get; set; }
  }
}
