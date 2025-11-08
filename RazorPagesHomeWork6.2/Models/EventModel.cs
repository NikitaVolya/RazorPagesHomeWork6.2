using System.ComponentModel.DataAnnotations;

namespace RazorPagesHomeWork6._2.Models
{
    public class EventModel
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required, MaxLength(100)]
        public string Location { get; set; }

        public List<ParticipantModel> Participants { get; set; } = new();
    }
}
