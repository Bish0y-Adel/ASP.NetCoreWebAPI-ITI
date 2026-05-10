using System.ComponentModel.DataAnnotations;

namespace WebClient.ViewModels
{
    public class Course
    {
        public int id { get; set; }

        public string? name { get; set; }

        public string? discription { get; set; }
        public int? duration { get; set; } = 0;
    }
}
