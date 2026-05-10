using Microsoft.AspNetCore.Mvc;

using WebClient.ViewModels;

namespace WebClient.Controllers
{
    public class CourseController : Controller
    {
        private readonly HttpClient client;
        public CourseController()
        {
            client = new HttpClient();
            client.BaseAddress = new Uri("https://localhost:7152/api/");
        }

        public IActionResult Index()
        {
            var response = client.GetAsync("course").Result;
            if (response.IsSuccessStatusCode)
            {
                var courses = response.Content.ReadAsAsync<IEnumerable<Course>>().Result;
                return View(courses);
            }
            return BadRequest();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Course course)
        {
            var response = client.PostAsJsonAsync("course", course).Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();

        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var response = client.GetAsync($"course/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                var course = response.Content.ReadAsAsync<Course>().Result;
                return View(course);
            }
            return NotFound();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var response = client.GetAsync($"course/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                var course = response.Content.ReadAsAsync<Course>().Result;
                return View(course);
            }
            return NotFound();
        }

        [HttpPost]
        public IActionResult Edit([FromRoute] int id, Course course)
        {
            var response = client.PutAsJsonAsync($"course/{id}", course).Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var response = client.DeleteAsync($"course/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return BadRequest();
        }
    }
}
