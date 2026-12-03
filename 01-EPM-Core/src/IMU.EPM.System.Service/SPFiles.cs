using System;
using Microsoft.SharePoint.Client;
using System.Net;
namespace IMU.EPM.System.Service
{
  public static class SPFiles
  {
    private static readonly string _libraryUrl;
    private static readonly string _libraryName;
    private static readonly string _spUsername;
    private static readonly string _spPassword;
    static SPFiles()
    {      
      _spUsername = global::System.Configuration.ConfigurationManager.AppSettings["SPUsername"];
      _spPassword = global::System.Configuration.ConfigurationManager.AppSettings["SPPassword"];
      _libraryUrl = global::System.Configuration.ConfigurationManager.AppSettings["SPUrl"];
      _libraryName  = global::System.Configuration.ConfigurationManager.AppSettings["SPLibName"];
    }

    public static void UploadFile(DTO.ReviewFile file, out string fileUrl)
    {
      using (var context = new ClientContext(_libraryUrl))
      {
        context.Credentials = new global::System.Net.NetworkCredential(_spUsername, _spPassword);
        string fileName = Guid.NewGuid() + "." + file.FileName.Substring(file.FileName.LastIndexOf('.') + 1);
        var fileInfo = new FileCreationInformation
        {
          Content = Convert.FromBase64String(file.FileBase64),
          Overwrite = true,
          Url = fileName
        };
        Web webCall = context.Web;
        List library = webCall.Lists.GetByTitle(_libraryName);
        library.RootFolder.Files.Add(fileInfo);
        context.ExecuteQuery();
        fileUrl = $"{_libraryUrl}/{_libraryName}/{fileInfo.Url}";
      }
    }

    public static void UploadFile(DTO.PlanApprovalFile file, out string fileUrl)
    {
      using (var context = new ClientContext(_libraryUrl))
      {
        context.Credentials = new global::System.Net.NetworkCredential(_spUsername, _spPassword);
        string fileName = Guid.NewGuid() + "." + file.FileName.Substring(file.FileName.LastIndexOf('.') + 1);
        var fileInfo = new FileCreationInformation
        {
          Content = Convert.FromBase64String(file.FileBase64),
          Overwrite = true,
          Url = fileName
        };
        Web webCall = context.Web;
        List library = webCall.Lists.GetByTitle(_libraryName);
        library.RootFolder.Files.Add(fileInfo);
        context.ExecuteQuery();
        fileUrl = $"{_libraryUrl}/{_libraryName}/{fileInfo.Url}";
      }
    }

    public static void DeleteFile(string sharepointFileUrl)
    {
      using (var context = new ClientContext(_libraryUrl))
      {
        var fileUri = new Uri(sharepointFileUrl);
        context.Credentials = new NetworkCredential(_spUsername, _spPassword);
        Web webCall = context.Web;       
        try
        {
          File fileToDelete = webCall.GetFileByServerRelativeUrl(fileUri.AbsolutePath);
          context.Load(fileToDelete);
          fileToDelete.DeleteObject();
          context.ExecuteQuery();
        }
        catch
        {
        }
        
      }
    }

    public static byte[] DownloadFile(string sharepointFileUrl)
    {
      using (var context = new ClientContext(_libraryUrl))
      {
        var fileUri = new Uri(sharepointFileUrl);
        context.Credentials = new global::System.Net.NetworkCredential(_spUsername, _spPassword);
        var fileInfo = Microsoft.SharePoint.Client.File.OpenBinaryDirect(context,  fileUri.AbsolutePath);
        using(var memoryStream = new global::System.IO.MemoryStream())
        {
          fileInfo.Stream.CopyTo(memoryStream);          
          return memoryStream.ToArray();
        }        
      }
    }
  }
}
