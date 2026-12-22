namespace MVC02.ViewModels.Session
{
    public class SessionDetailsViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public string TrainerName { get; set; } = default!;
        public int Capacity { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string TimeRangeDisplay { get; set; } = default!;
        public TimeSpan Duration => EndDate - StartDate;
        public string Status => StartDate > DateTime.Now ? "Upcoming" :
            EndDate < DateTime.Now ? "Completed" : "Ongoing";

    }
}
