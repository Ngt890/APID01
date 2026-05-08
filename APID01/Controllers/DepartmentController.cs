

using APID01.Model;
using APID01.Repo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MySol.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {

        private readonly IGenericRepo<Student> _studentRepo;

        private readonly IDepartmentRepo _departmentRepo;

        public DepartmentController(IGenericRepo<Student> studentRepo, IDepartmentRepo departmentRepo)
        {
            _studentRepo = studentRepo;
            _departmentRepo = departmentRepo;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var departments = _departmentRepo.GetAll().ToList();
            var students = _studentRepo.GetAll().ToList();

            var result = departments.Select(d =>
            {
                var deptStudents = students
                    .Where(s => s.DeptId == d.id)
                    .Select(s => s.Name)
                    .ToList();

                return new Models.DTOs.Departments.DepartmentGetAllDTO
                {
                    DepartmentName = d.Name,
                    StudentNames = deptStudents,
                    count = deptStudents.Count,
                    Message = deptStudents.Count > 1 ? "Too many Students" : "Normal"
                };
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var dept = _departmentRepo.GetById(id);

            if (dept == null)
                return NotFound(new { message = "Department not found" });

            var dto = new Models.DTOs.Departments.DepartmentGetDTO
            {
                ID = dept.id,
                Name = dept.Name,
                Location = dept.Location,
               // Manager = dept.Manager,
                PhoneNumber = dept.PhoneNumber
            };

            return Ok(dto);
        }

        [HttpPost]
        public IActionResult Add(Models.DTOs.Departments.DepartmentCreateEditDTO deptDto)
        {
            var dept = new Department()
            {
                Location = deptDto.Location,
               // Manager = deptDto.Manager,
                Name = deptDto.Name,
                PhoneNumber = deptDto.PhoneNumber
            };
            _departmentRepo.Add(dept);

            return Ok(dept);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Models.DTOs.Departments.DepartmentCreateEditDTO dto)
        {
            var dept = _departmentRepo.GetById(id);

            if (dept == null)
                return NotFound(new { message = "Department not found" });

            dept.Name = dto.Name;
            dept.Location = dto.Location;
           // dept. = dto.Manager;
            dept.PhoneNumber = dto.PhoneNumber;

            _departmentRepo.Update(dept);

            return Ok(new Models.DTOs.Departments.DepartmentGetDTO()
            {
                ID = dept.id,
              //  Manager = dept.Manager,
                Location = dept.Location,
                Name = dept.Name,
                PhoneNumber = dept.PhoneNumber
            });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var dept = _departmentRepo.GetById(id);

            if (dept == null)
                return NotFound(new { message = "Department not found" });

            _departmentRepo.Delete(dept);
            return Ok();
        }
    }
}
































//using APID01.Model;
//using APID01.Repo;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace APID01.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class DepartmentController : ControllerBase
//    {

//        private readonly IGenericRepo<Student> _studentRepo;

//        private readonly IDepartmentRepo _departmentRepo;


//        public DepartmentController(IGenericRepo<Student> studentRepo, IDepartmentRepo departmentRepo)
//        {
//            _studentRepo = studentRepo;
//            _departmentRepo = departmentRepo;
//        }
//        [HttpGet]
//        public IActionResult GetAll()
//        {

//            var depts = _departmentRepo.GetAll();
//            if (depts.Count == 0)
//            {
//                return NotFound();
//            }
//            return Ok(new { data = depts, msg = "Departments is retreived Sucessfully" });
//        }



//        ////relative path ::relative on previous segement       [Route("getbyid")] 
//        ///absoulte path ::  Take data from query string      [Route("/getbyid")] 

//        [HttpGet("by-id/{id:int}")] 

//        public IActionResult GetbyId(int id)
//        {
//            var dept = _departmentRepo.GetById(id);
//            if (dept == null) { return NotFound(); }
//            return Ok(new { data = dept, msg = "Department is retreived Sucessfully" });
//        }

//        [HttpGet("by-name/{name:alpha}")]

//        public IActionResult GetbyName(string Name)
//        {
//            var depts = _departmentRepo.GetByName(Name);
//            if (depts == null) { return NotFound(); }
//            return Ok(new { data = depts, msg = "Department is retreived Sucessfully" });
//        }

//        [HttpPost]
//        public IActionResult Add(Department dept)
//        {
//            if (dept == null)
//                return NotFound();
//            _departmentRepo.Add(dept);
//            //Handle 201 created
//            return CreatedAtAction(nameof(GetbyId), new { id = dept.id } ,new { msg=$"Departnment { dept.Name}   has been created" });

//        }//Created w Created AtAction ::Redirecct to Action .

//        //HttpPatch : one something will be edited
//        //HttpPut ::all objerct
//        [HttpPut("{id}")]
//        public IActionResult Edit(Department dept, int id)
//        {
//            if (dept == null) return NotFound();
//            var edited= _departmentRepo.GetById(id);
//            if (edited == null) { return NotFound(); }
//               _departmentRepo.Update(edited);
//          return Ok(new {msg= "Department is updated  Sucessfully" });


//        }
//        [HttpDelete("{id:int}")]
//        public IActionResult Delete(int id)
//        {
//            var depts = _departmentRepo.GetById(id);    
//            if (depts == null) {return NotFound(); }
//            _departmentRepo.Delete(depts);
//            return Ok(depts);
//        }

//    }


//    }

