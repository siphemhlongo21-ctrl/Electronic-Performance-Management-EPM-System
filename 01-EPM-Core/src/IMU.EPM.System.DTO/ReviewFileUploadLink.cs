using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewFileUploadLink
  {
    public int ReviewFileUploadLinkId { get; set; }
    public int ReviewId { get; set; }
    public int ReviewFileTypeId { get; set; }
    public string Title { get; set; }
    public string Link { get; set; }
    public string AddedBy { get; set; }
    public DateTime DateAdded { get; set; }
  }
}
