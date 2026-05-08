using APID01.CustomValidation;

namespace APID01.DTOS.Students
{
    public class StudentGetDTO
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }
        public string Image { get; set; }
        public int Level { get; set; }
        public string Email { get; set; }
        [MatchAgeValidation]
        public DateTime DateOfBirth { get; set; }
        public int DeptID { get; set; }
    }
}
