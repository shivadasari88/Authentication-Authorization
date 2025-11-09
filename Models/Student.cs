

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Authentication_Authorization.Models

{
    public class Student
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int StudentId { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }

        public DateTime EnrollmentDate { get; set; }
    }
}
