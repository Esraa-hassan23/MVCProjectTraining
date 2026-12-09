namespace MVC02.ViewModels.Member
{
    public class MemberDetailsViewModel :MemberViewModel
    {
        public string DateOfBirth { get; set; } = default!;
        public string?  Address { get; set; }
        public string? PlanName { get; set; }

        public string? MembershipStartDate { get; set; } = default!;
        public string? MembershipEndDate { get; set; } = default!;
        public string?  MembershipStatus { get; set; } = default!;
    }
}
