using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly ILogger<StudentController> _logger;
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService, ILogger<StudentController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }
        // GET /api/student
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _studentService.GetAll();
            return Ok(students);
        }
        // GET /api/student/1
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            _logger.LogInformation("Fetching student with Id {Id}", id);
            var student = _studentService.GetById(id);
            if (student is null)
                return NotFound($"Student with Id {id} not found.");
            return Ok(student);
        }
        // POST /api/student
        [HttpPost]
        public IActionResult Add(Student student)
        {
            try
            {
                _logger.LogInformation("Adding new student: {Student}", student);
                if (string.IsNullOrWhiteSpace(student.Name))
                {
                    _logger.LogError("Attempted to add a student with an empty name.");
                    return BadRequest("Student name is required.");
                }
                var created = _studentService.Add(student);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding student: {Student}", student);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while adding the student.");
            }
        }
    }
}
