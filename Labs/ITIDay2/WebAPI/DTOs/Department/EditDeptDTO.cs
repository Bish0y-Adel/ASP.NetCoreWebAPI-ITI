using Swashbuckle.AspNetCore.Annotations;

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace WebAPI.DTOs.Department
{
    public class EditDeptDTO
    {

        public int DeptId { get; set; }


        public string DeptName { get; set; }


        public string DeptDesc { get; set; }


        [StringLength(50)]
        public string DeptLocation { get; set; }


        public int? DeptManager { get; set; }

        public DateOnly? ManagerHiredate { get; set; }
    }
}
