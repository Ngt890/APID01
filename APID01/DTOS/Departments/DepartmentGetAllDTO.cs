namespace MySol.Models.DTOs.Departments
{
    public class DepartmentGetAllDTO
    {
        public string DepartmentName { get; set; }
        public List<string> StudentNames { get; set; }
        public int count { get; set; }
        public string Message { get; set; }
    }
}
