using System.ComponentModel.DataAnnotations;

namespace HospiTime.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Specialty { get; set; }

        public string ImageUrl { get; set; }

    }
}
