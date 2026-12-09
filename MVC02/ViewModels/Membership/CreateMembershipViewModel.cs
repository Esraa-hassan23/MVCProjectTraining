using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Membership
{
    public class CreateMembershipViewModel
    {
        [Display(Name ="Plan")]
        [Range(1,int.MaxValue, ErrorMessage = "Please Choose a plan")]
        public int PlanId { get; set; }

        [Display(Name = "Member")]
        [Range(1, int.MaxValue, ErrorMessage = "Please Choose a Member")]
        public int MemberId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name ="Start Date")]
        public DateTime? StartDate { get; set; }
    }
}
