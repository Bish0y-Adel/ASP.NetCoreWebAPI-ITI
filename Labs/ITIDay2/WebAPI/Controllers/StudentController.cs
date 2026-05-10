using AutoMapper;
using AutoMapper.QueryableExtensions;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using WebAPI.DTOs.Student;
using WebAPI.Models;
using WebAPI.Repositories;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper _Mapper;

        public StudentController(IUnitOfWork _unitOfWork, IMapper _mapper)
        {
            unitOfWork = _unitOfWork;
            _Mapper = _mapper;
        }

        //=========================================================

        [EndpointSummary("Get All Students with thier Depts")]
        [EndpointDescription("Call: localHost/api/student")]
        [HttpGet]
        public IActionResult GetAll()
        {
            //var students = _Mapper.Map < IQueryable<GetStudentDTO>>(Db.Students);


            return Ok(unitOfWork.StudentRepo.Query().ProjectTo<GetStudentDTO>(_Mapper.ConfigurationProvider).ToList());
        }

        [HttpGet(nameof(GetStudentsPage))]
        public IActionResult GetStudentsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 3)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest("Page number and page size must be greater than 0.");

            int totalStudents = unitOfWork.StudentRepo.Query().Count();
            var totalPages = (int)Math.Ceiling(totalStudents / (double)pageSize);
            
            
            if (pageNumber > totalPages)
                return NotFound("Page not Found");


            var students = unitOfWork.StudentRepo.Query()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<GetStudentDTO>(_Mapper.ConfigurationProvider)
                .ToList();
            return Ok(students);
        }

        [ProducesResponseType(typeof(GetStudentDTO), 200)]    
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            //var s = _ITIDBContext.Students.FirstOrDefault(s=>s.StId==id);
            return Ok(_Mapper.Map<GetStudentDTO>(unitOfWork.StudentRepo.GetById(s => s.StId == id)));
        }

        [HttpPost]
        public IActionResult Create(CreateStudentDTO studentDTO)
        {
            if (studentDTO == null)
                return BadRequest();
            if (ModelState.IsValid) 
            {
                Student newStu = _Mapper.Map<Student>(studentDTO);
                unitOfWork.StudentRepo.Add(newStu);
                unitOfWork.SaveChanges();
                return CreatedAtAction(nameof(GetById), new { id = newStu.StId}, studentDTO);
            }
            return BadRequest();
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, UpdateStudentDTO studentDTO)
        {
            if (studentDTO == null || id != studentDTO.StId)
                return BadRequest();
            if (ModelState.IsValid)
            {
                Student updatedStu = _Mapper.Map<Student>(studentDTO);
                unitOfWork.StudentRepo.Update(updatedStu);
                unitOfWork.SaveChanges();
                return Ok(studentDTO);
            }
            return BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            Student? s = unitOfWork.StudentRepo.Query().Include(s => s.Dept).Include(s => s.StSuperNavigation).FirstOrDefault(s => s.StId == id);
            if (s == null)
                return NotFound();
            unitOfWork.StudentRepo.Delete(id);
            unitOfWork.SaveChanges();
            return Ok(_Mapper.Map<GetStudentDTO>(s));
        }
    }
}
