using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.DTO
{
  public class ReviewComment
  {
    public int CommentId { get; set; }
    public int CommentIdentifier { get; set; }
    public string Comment { get; set; }
    public int CommentTypeId { get; set; }
  }
}
