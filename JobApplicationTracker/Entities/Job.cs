using System.ComponentModel.DataAnnotations;

namespace JobApplicationTracker.Entities
{
    public class Job
    {
        public int Id { get; set; }

        [StringLength(255)]
        public string? Title { get; set; }

        [StringLength(50)]
        public string? Company { get; set; }

        [StringLength(50)]
        public string? Status { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [StringLength(255)]
        public string? JobUrl { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateApplied { get; set; }
    }
}
