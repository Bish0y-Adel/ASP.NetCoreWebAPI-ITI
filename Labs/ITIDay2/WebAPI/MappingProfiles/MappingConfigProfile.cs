using AutoMapper;

using WebAPI.DTOs.Department;
using WebAPI.DTOs.Student;
using WebAPI.Models;

namespace WebAPI.MappingProfiles
{
    public class MappingConfigProfile:Profile
    {
        public MappingConfigProfile()
        {
            CreateMap<Student, GetStudentDTO>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Dept.DeptName))
                .ForMember(dest => dest.SupervisorName, opt => opt.MapFrom(src => src.StSuperNavigation.StFname + " " + src.StSuperNavigation.StLname));

            CreateMap<CreateStudentDTO, Student>();

            CreateMap<UpdateStudentDTO, Student>();

            CreateMap<Department,GetDeptDTO>()
                .ForMember(m=>m.ManagerName,opt=>opt.MapFrom(src=>src.DeptManagerNavigation.InsName))
                .ForMember(m=>m.StudentsNumber,opt=>opt.MapFrom(src=>src.Students.Count));  


            CreateMap<EditDeptDTO,Department>();

        }
    }
}
