namespace JobApplicationTracker.Models
{
    public class JobViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Company { get; set; }
        public string? Status { get; set; }
        public string? Location { get; set; }
        public string? JobUrl { get; set; }
        public DateTime? DateApplied { get; set; }
    }
}
