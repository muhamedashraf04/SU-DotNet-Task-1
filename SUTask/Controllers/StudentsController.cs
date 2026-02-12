using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SUTask.DTOs;
using SUTask.Models;

namespace SUTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly DBContext _context;

        public StudentsController(DBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task <ActionResult<IEnumerable<Student>>> GetAllStudents()
        {
            return await _context.Students.Where(s => !s.IsDeleted).ToListAsync();
        }
        [HttpGet ("{id}")]
        public async Task <ActionResult<Student>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null || student.IsDeleted == true)
            {
                return NotFound();
            }
            return student;
        }

        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(NewStudentDTO? dto)
        {
            if(dto == null)
            {
                return BadRequest("Please re-check your input");
            }
            if (dto.GPA<0.0m || dto.GPA > 4.0m)
            {
                return BadRequest("GPA must be between 0.0 and 4.0");
            }
            if (dto.EnrollmentDate> DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest("Enrollment date must be in the future");
            }

            var student = new Student
            {
                StudentId = dto.StudentId,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                BirthDate = dto.BirthDate,
                Gender = dto.Gender,
                Major = dto.Major,
                EnrollmentDate = dto.EnrollmentDate,
                GPA = dto.GPA
            };
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStudent), new { id = student.id }, student);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateStudent(int id, UpdateStudentDTO dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            if (dto.GPA<0.0m || dto.GPA > 4.0m)
            {
                return BadRequest("GPA must be between 0.0 and 4.0");
            }
            if (dto.EnrollmentDate> DateOnly.FromDateTime(DateTime.Now))
            {
                return BadRequest("Enrollment date must be in the future");
            }

            student.StudentId = dto.StudentId;
            student.FirstName = dto.FirstName;
            student.LastName = dto.LastName;
            student.BirthDate = dto.BirthDate;
            student.Gender = dto.Gender;
            student.Major = dto.Major;
            student.EnrollmentDate = dto.EnrollmentDate;
            student.GPA = dto.GPA;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult> EditStudent(int id, [FromBody]EditStudentDTO dto)
        {
            var student=await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            if (dto.GPA.HasValue)
            {
                if (dto.GPA < 0.0m || dto.GPA > 4.0m)
                {
                    return BadRequest("GPA must be between 0.0 and 4.0");
                }
                student.GPA = dto.GPA.Value;
            }

            if (dto.Major != null)
            {
                student.Major = dto.Major;
            }
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteStudent(int id)
        {
            var student =await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            if (student.IsDeleted == true)
            {
                return NotFound();
            }
            student.IsDeleted = true;
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
