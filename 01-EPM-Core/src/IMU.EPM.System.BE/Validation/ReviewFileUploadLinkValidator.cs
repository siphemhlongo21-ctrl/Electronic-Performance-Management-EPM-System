using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewFileUploadLink
  {

    protected override IValidator GetValidator()
    {
      return new ReviewFileUploadLinkValidator();
    }

    class ReviewFileUploadLinkValidator: AbstractValidator<ReviewFileUploadLink>
    {

      public ReviewFileUploadLinkValidator()
      {
        RuleFor(x => x.Title).NotEmpty().WithMessage("File title is required.");
        RuleFor(x => x.Link).NotEmpty().WithMessage("The file link is required.");
        RuleFor(x => x.ReviewFileTypeId).NotEqual(ReviewFileTypeEnum.None).WithMessage("File type is required.");
        RuleFor(x => x.AddedBy).NotEmpty().WithMessage("Service number of person adding file is required.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("Date file was added is required.");
      }
    }
  }
  
}
