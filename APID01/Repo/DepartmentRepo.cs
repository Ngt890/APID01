using APID01.Model;

namespace APID01.Repo
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly AppDBContext _context;

        public DepartmentRepo(AppDBContext context)
        {
            _context = context;
        }

        public List<Department> GetAll()
        {
            return _context.Departments.ToList();
        }

        public Department GetById(int id)
        {
            return _context.Departments
                .FirstOrDefault(d => d.id == id);
        }

        public Department GetByName(string name)
        {
            return _context.Departments
                .FirstOrDefault(d => d.Name == name);
        }

        public void Add(Department entity)
        {
            _context.Departments.Add(entity);
            _context.SaveChanges();
        }

        public void Update(Department entity)
        {
            _context.Departments.Update(entity);
            _context.SaveChanges();
        }

        public void Delete(Department entity)
        {
            _context.Departments.Remove(entity);
            _context.SaveChanges();
        }
    }
}
