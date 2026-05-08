using APID01.DTOS;
using APID01.Model;
using APID01.Repo;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;

namespace APID01.Repo
{                // IF THIS STUDENT   IT WILL BE A STUDENT 

    public class StudentRepo : IGenericRepo<Student> 
    {
        private readonly AppDBContext _context;

        public StudentRepo(AppDBContext context)
        {
            _context = context;
        }
     
        public void Add(Student entity)
        {
             _context.Set<Student>().Add(entity);
              _context.SaveChanges();
        }

        public void Delete( Student entity )
        {
            _context.Set<Student>().Remove(entity);
             _context.SaveChanges();
        }

        public List<Student> GetAll()
        {
            return  _context.Students
               .Include(s => s.Department)
               .ToList();
        }

        public Student GetById(int id)
        {
            return  _context.Students
              .Include(s => s.Department)
                .FirstOrDefault(s => s.SSN== id);
        }

        public void Update(Student entity)
        {
            _context.Set<Student>().Update(entity);
            _context.SaveChanges();
        }












    }
}