using APID01.DTOS.Students;
using APID01.Model;
using APID01.Repo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APID01.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IGenericRepo<Student> _studentRepo;

        private readonly IDepartmentRepo _departmentRepo;
        public StudentController(IGenericRepo<Student> studentRepo, IDepartmentRepo departmentRepo)
        {
            _studentRepo = studentRepo;
            _departmentRepo = departmentRepo;
        }

        //Get all students with Department
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _studentRepo.GetAll();
            if (!students.Any())
                return NotFound();

            var data = students.Select(e => new StudentDTO
            {
                StudentName = e.Name,
                DepartmentName = e.Department != null ? e.Department.Name : "No Department",
                Message = "Student Name is " + e.Name + " Enrolled in " +
               (e.Department != null ? e.Department.Name : "No Department")
            }).ToList();
            return Ok(data);
        }




        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student= _studentRepo.GetById(id);
         if(student == null) return NotFound();

            var data = new StudentDTO
            {
                StudentName =student.Name,
                DepartmentName = student.Department != null ? student.Department.Name : "No Department",
                Message = $"Student Name is {student.Name} Enrolled in {student.Department?.Name ?? "No Department"} Department"
            };

            return Ok(data);

       

        }
        [HttpPost]
        public IActionResult Add(StudentCreateEditDTO dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Address = dto.Address,
                Image = dto.Image,
                Level = dto.Level,
                Email = dto.Email,
                DoB = dto.DateOfBirth,
                DeptId = dto.DeptID
            };

            _studentRepo.Add(student);
            return Ok(new StudentGetDTO
            {
                ID = student.SSN     , 
                Name = student.Name,
                Age = student.Age,
                Address = student.Address,
                Image = student.Image,
                Level = student.Level,
                Email = student.Email,
                DateOfBirth = student.DoB,
                DeptID = student.DeptId
            });
        }
        //[HttpPost]
        //public IActionResult Add(StudentDTO dto)
        //{
        //    var dept = _departmentRepo.GetByName(dto.DepartmentName);

        //    if (dept == null)
        //        return BadRequest("Department not found");

        //    var student = new Student
        //    {
        //        Name = dto.StudentName,
        //        DeptId = dept.id
        //    };

        //    _studentRepo.Add(student);

        //    return Ok("Added Successfully");
        //}
        [HttpPut("{id}")]
        public IActionResult Update(int id, StudentCreateEditDTO dto)
        {
            var student = _studentRepo.GetById(id);

            if (student == null)
                return NotFound(new { message = "Student not found" });

            student.Name = dto.Name;
            student.Age = dto.Age;
            student.Address = dto.Address;
            student.Image = dto.Image;
            student.Level = dto.Level;
            student.Email = dto.Email;
            student.DoB = dto.DateOfBirth;
            student.DeptId = dto.DeptID;

            _studentRepo.Update(student);

            return Ok(new StudentGetDTO
            {
                ID = student.SSN,
                Name = student.Name,
                Age = student.Age,
                Address = student.Address,
                Image = student.Image,
                Level = student.Level,
                Email = student.Email,
                DateOfBirth = student.DoB,
                DeptID = student.DeptId
            });
        }


        // [HttpPut("{ssn}")]
        //public IActionResult Edit(int ssn, Student student)
        //    {
        //     var existing =_studentRepo.GetById(ssn);
        //         if (existing == null)
        //         return NotFound();
        //     _studentRepo.Update(existing);

        //     return Ok(new { msg = "Student updated successfully" });
        //   }


        [HttpDelete("{ssn:int}")]
        public IActionResult Delete(int ssn)
        {
            var student = _studentRepo.GetById(ssn);
            if (student == null)
                return NotFound();

          _studentRepo.Delete(student);
            return Ok(student);
        }
    }


}





