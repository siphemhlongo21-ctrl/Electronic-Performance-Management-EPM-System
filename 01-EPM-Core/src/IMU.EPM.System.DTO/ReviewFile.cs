using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewFile
  {
    public int ReviewFileId { get; set; }
    public int ReviewId { get; set; }
    public string FileBase64 { get; set; }
    public int ReviewFileTypeId { get; set; }
    public string Title { get; set; }
    public string FileName { get; set; }
    public string AddedBy { get; set; }
    public DateTime DateAdded { get; set; }

  }

  public class PagedReviewFile
  {
    public int TotalResults { get; set; }
    public int FilteredResults { get; set; }
    public List<ReviewFile> Data { get; set; }
  }
}
