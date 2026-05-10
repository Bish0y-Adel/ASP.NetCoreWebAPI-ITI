using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using WebAPI.Models;

namespace WebAPI.DTOs.Student
{
    public class GetStudentDTO
    {

        public int StId { get; set; }

      
        public string StFname { get; set; }

       
        public string StLname { get; set; }

        
        public string StAddress { get; set; }

        
        public int? StAge { get; set; }

        public string DepartmentName { get; set; }

        public string SupervisorName { get; set; }

    }
}
