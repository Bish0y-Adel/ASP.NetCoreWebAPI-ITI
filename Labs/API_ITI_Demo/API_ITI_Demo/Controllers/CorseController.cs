using API_ITI_Demo.Data;
using API_ITI_Demo.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_ITI_Demo.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly AppDbContext _DBcontext;

        public CourseController(Data.AppDbContext context)
        {
            _DBcontext = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var courses = _DBcontext.Courses.ToList();
            if (courses.Any())
            {
                return Ok(courses);
            }
            return NotFound();
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var course = _DBcontext.Courses.Find(id);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        [HttpGet("GetByName/{name:alpha}")]
        public IActionResult GetByName(string name)
        {
            var course = _DBcontext.Courses.FirstOrDefault(c => c.Name == name);
            if (course == null)
            {
                return NotFound();
            }
            return Ok(course);
        }

        //create course
        [HttpPost]
        public IActionResult Post(Course course)
        {
            if (course == null)
                return BadRequest();

            if (ModelState.IsValid)
            {
                _DBcontext.Courses.Add(course);
                _DBcontext.SaveChanges();
                return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
            }
            else
            {
                return BadRequest();
            }

        }

        [HttpPut("{id:int}")]
        public IActionResult Put(int id, Course Newcourse)
        {
            if (Newcourse == null || id != Newcourse.Id)
                return BadRequest();

            var OldCourse = _DBcontext.Courses.Find(id);
            if (OldCourse == null)
                return NotFound();


            if (ModelState.IsValid)
            {

                OldCourse.Name = Newcourse.Name;
                OldCourse.Discription = Newcourse.Discription;
                OldCourse.Duration = Newcourse.Duration;

                _DBcontext.SaveChanges();

                return NoContent();
            }
            else
            {
                return BadRequest();
            }

        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _DBcontext.Courses.Find(id);
            if (course == null)
                return NotFound();

            _DBcontext.Courses.Remove(course);
            _DBcontext.SaveChanges();
            return Ok(_DBcontext.Courses.ToList());

        }
    }

}