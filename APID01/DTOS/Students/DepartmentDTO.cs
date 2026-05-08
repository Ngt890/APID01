using System.ComponentModel.DataAnnotations;

namespace APID01.DTOS.Students
{
    public class DepartmentDTO
    {
 
        [Required ]
        [MaxLength(100)]
        public string Name { get; set; }

        public string Manager { get; set; }


    }
}
