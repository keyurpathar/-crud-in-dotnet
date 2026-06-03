using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Video1.Models;

namespace Video1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController2 : ControllerBase
    {
        private static List<Student> students = new List<Student>()
        {
            new Student { id  = 1 , Name = "john deo", Email = "john@john.com" , Address = "Surat" },
            new Student { id = 2 ,Name = "kishan lad" , Email = "kishan@gmail.com" , Address = "Jmanagar"}
        };

        [HttpGet]
        public ActionResult GetAll()
        {
            return Ok(students);
        }

        [HttpGet("{id}")]
        public ActionResult GetById(int id)
        {
            var student = students.FirstOrDefault(s => s.id == id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        [HttpPost]
        public ActionResult Create(Student student)
        {
            students.Add(student);

            return Ok(student);
        }

        [HttpPost("bulk")]
        public ActionResult CreateMany(List<Student> manystudents)
        {
            students.AddRange(manystudents);
            return Ok(students);
        }


        [HttpPut("{id}")]
        public ActionResult Update(int id, Student studentToUpdate)
        {
            var student = students.FirstOrDefault(s => s.id == id);

            if(student == null)
            {
                return NotFound();
            }

            student.Name = studentToUpdate.Name;
            student.Email = studentToUpdate.Email;

            return Ok(student); 

        }

        [HttpDelete("{id}")]

        public ActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s=> s.id == id);

            if(student == null)
            {
                return NotFound();
            }

            students.Remove(student);

            return Ok(student);

        }


    }
}
