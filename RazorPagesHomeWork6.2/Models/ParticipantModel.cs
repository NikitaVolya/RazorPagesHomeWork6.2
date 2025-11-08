using System.ComponentModel.DataAnnotations;

namespace RazorPagesHomeWork6._2.Models
{
    public class ParticipantModel
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public List<EventModel> Events { get; set; } = new();
    }
}
