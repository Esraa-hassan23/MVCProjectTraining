using System.ComponentModel.DataAnnotations;

namespace MVC02.ViewModels.Session
{
    public class UpdateSessionViewModel
    {
        [Required(ErrorMessage = "Trainer Field is Required!")]
        [Display(Name = "Trainer")]
        public int TrainerId { get; set; }


        [Required(ErrorMessage = "Description Field is Required!")]
        [StringLength(100, ErrorMessage = "Description shouldn't exceed 100 chars")]
        public string Description { get; set; } = default!;



        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "Date Field is Required!")]
        public DateTime StartDate { get; set; }



        [DataType(DataType.DateTime)]
        [Required(ErrorMessage = "Date Field is Required!")]
        public DateTime EndDate { get; set; }
    }
}
