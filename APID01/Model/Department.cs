using System.ComponentModel.DataAnnotations;

namespace APID01.Model
{
    public class Department
    {
        [Key]
        public int id{  get; set; }

        public string Name { get; set; }
        public string? Location { get; set; }
        public string PhoneNumber { get; set; }

     

        public ICollection<Student> students=new HashSet<Student>();
        public DateTime? OpenDate {  get; set; }

    }
}
