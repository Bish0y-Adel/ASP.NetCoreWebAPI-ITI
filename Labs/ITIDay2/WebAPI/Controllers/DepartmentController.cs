using AutoMapper;
using AutoMapper.QueryableExtensions;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using WebAPI.DTOs.Department;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly ITIDBContext Db;
        private readonly IMapper _Mapper;

        public DepartmentController(ITIDBContext db, IMapper mapper)
        {
            Db = db;
            _Mapper = mapper;
        }

        //=========================================================
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Db.Departments.ProjectTo<GetDeptDTO>(_Mapper.ConfigurationProvider).ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {

            return Ok(_Mapper.Map<GetDeptDTO>(Db.Departments.Find(id)));

        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, EditDeptDTO UpdatedDTO)
        {
            if (UpdatedDTO == null || id != UpdatedDTO.DeptId)
                return BadRequest();

            if (ModelState.IsValid)
            {

                Department dept = _Mapper.Map<Department>(UpdatedDTO);
                Db.Departments.Update(dept);
                Db.SaveChanges();
                return Ok(UpdatedDTO);
            }
            else
                return BadRequest();
        }

        [HttpPost]
        public IActionResult Create(EditDeptDTO Dto)
        {
            if (ModelState.IsValid) 
            {

                if(Db.Departments.Any(d=>d.DeptId==Dto.DeptId))
                    return BadRequest("Department with the same ID already exists.");
                Department dept = _Mapper.Map<Department>(Dto);
                Db.Departments.Add(dept);
                Db.SaveChanges();
                return Ok(Dto);
            }
            else
                return BadRequest();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var dept = Db.Departments.Find(id);
            if (dept == null)
                return NotFound();

            Db.Departments.Remove(dept);
            Db.SaveChanges();
            return Ok(dept);
        }

    }
}
