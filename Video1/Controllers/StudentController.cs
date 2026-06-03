using Microsoft.AspNetCore.Mvc;
using Video1.Models;

namespace Video1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase  
    {
        [HttpGet]
        public IEnumerable<Student> getstudentname()
        {
            return College.Students;
            
        }

        [HttpGet("{id = int}")]
        public Student getstudentbyid(int id)
        {
            return College.Students.Where(n => n.id == id).FirstOrDefault();

        }
    }
}
