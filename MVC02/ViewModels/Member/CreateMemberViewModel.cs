using System.ComponentModel.DataAnnotations;
using MVC02.Entities.Enums;

namespace MVC02.ViewModels.Member
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Photo Field is Required!")]
        [Display(Name="Member Profile Photo")]

        public IFormFile PhotoFile { get; set; } = default!;


        public int Id { get; set; }

        [Required(ErrorMessage = "Name Field is Required!")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name can't be less than 3 chars and not more than 50!")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name must contain only letters and spaces!")]
        public string Name { get; set; } = default!;



        [Required(ErrorMessage = "Date Field is Required!")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public string DOB { get; set; } = default!;



        [Required(ErrorMessage = "Phone Field is Required!")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^01[0125][0-9]{8}$",
         ErrorMessage = "Please enter a valid Egyptian phone number.")]
        public string Phone { get; set; } = default!;



        [Required(ErrorMessage = "Email Field is Required!")]
        [StringLength(100, ErrorMessage = "Email shouldn't exceed 100 chars")]
        [EmailAddress(ErrorMessage = " Inappropriate Email Foramt")]
        public string Email { get; set; } = default!;



        [Required(ErrorMessage ="Gender Field is Required")]
        [EnumDataType(typeof(Gender),ErrorMessage = "Gender Field is Mandatory (Male - Female)")]
        public Gender Gender { get; set; }


        [Required(ErrorMessage = "City Field is Required")]
        [StringLength(150,MinimumLength = 3 ,ErrorMessage = "City can't be less than 3 chars and not more than 150!")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City must contain only letters and spaces!")]
        public string City { get; set; } = default!;


        [Required(ErrorMessage = "Street Field is Required")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "Street can't be less than 3 chars and not more than 150!")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street must contain only letters and spaces!")]
        public  string Street { get; set; } = default!;



        [Required(ErrorMessage ="Building No. Field is Required")]
        [Range(1,9000,ErrorMessage ="Building No. range must be between 1 - 9000")]
        [Display(Name ="Building No.")]
        public int BuildingNumber { get; set; } = default!;
    }
}
