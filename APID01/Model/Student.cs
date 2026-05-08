using APID01.CustomValidation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APID01.Model
{
public class Student
        {
          [Key]
    public int SSN { get; set; }
        [Required]
        [MinLength(5)]
        [MaxLength(12)]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name must contain letters and spaces only")]
    public string Name { get; set; }
        [Range(18, 60)]

    public int Age { get; set; }
       [Required]
       [MatchAgeValidation]
    public DateTime DoB { get; set; }
        [Required]
        [EmailAddress]
    public string Email { get; set; }

    public string Address { get; set; }

    public string Image { get; set; }

    public int Level { get; set; }


        //STUDENT 1 ==>1 Department 
        [ForeignKey("Department")]
        public  int DeptId { get; set; }

        public Department? Department { get; set; }
        }
    }
