namespace MVC02.ViewModels.Session
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int TimeRangeDisplay { get; set; }
        public string Status => StartDate > DateTime.Now ? "UpComing" :
            EndDate < DateTime.Now ? "Completed" : "Ongoing";

    }
}
