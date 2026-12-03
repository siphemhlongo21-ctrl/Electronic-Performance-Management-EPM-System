using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
namespace IMU.EPM.System.BE
{
  public partial class ReviewFile
  {

    protected override IValidator GetValidator()
    {
      return new ReviewFileValidator();
    }
    class ReviewFileValidator: AbstractValidator<ReviewFile>
    {
      public ReviewFileValidator()
      {
        RuleFor(x => x.ReviewId).GreaterThan(0).WithMessage("File is being uploaded to an invalid review.");
        RuleFor(x => x.ReviewFileTypeId).NotEqual(ReviewFileTypeEnum.None).WithMessage("Invalid file type.");       
        RuleFor(x => x.Title).NotEmpty().WithMessage("File title is required.");
        RuleFor(x => x.FileName).NotEmpty().WithMessage("File name is required.");
        RuleFor(x => x.AddedBy).NotEmpty().WithMessage("Service number of person uploading file is required.");
        RuleFor(x => x.DateAdded).NotEmpty().WithMessage("Date for the file upload is required.");
      }
    }
  }
}
