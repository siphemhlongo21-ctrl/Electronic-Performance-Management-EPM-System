using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMU.EPM.System.BE
{
  public partial class ReviewComment
  {

    class ReviewCommentValidator: AbstractValidator<ReviewComment>
    {
      public ReviewCommentValidator()
      {
        RuleFor(x => x.CommentIdentifier).GreaterThan(0).WithMessage("Comment identifier invalid.");
        RuleFor(x => x.Comment).NotEmpty().WithMessage("Comment should not be empty.");
        RuleFor(x => x.CommentTypeId).NotEqual(CommentTypeEnum.None).WithMessage("Invalid comment type.");
        RuleFor(x => x.CommentedByServiceNumber).NotEmpty().WithMessage("Service number of person adding comment should not be empty.");
        RuleFor(x => x.CommentDate).NotEmpty().WithMessage("The date of this comment should not be empty.");
      }
    }
  }
}
