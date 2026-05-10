using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using WebAPI.Models;

namespace WebAPI.DTOs.Department
{
    public class GetDeptDTO
    {
        public int DeptId { get; set; }

       
        public string DeptName { get; set; }

       
        public string DeptDesc { get; set; }

       
        [StringLength(50)]
        public string DeptLocation { get; set; }

        
        public string ManagerName { get; set; }

        public DateOnly? ManagerHiredate { get; set; }


        public int StudentsNumber { get; set; }
    }
}
