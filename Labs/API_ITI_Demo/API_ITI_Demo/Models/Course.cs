using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace API_ITI_Demo.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        
        public string? Name { get; set; }

        
        public string? Discription { get; set; }

        [Range(1, 300)]
        public int? Duration { get; set; } = 0;
    }
}
