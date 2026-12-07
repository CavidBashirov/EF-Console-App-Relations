
using System.ComponentModel.DataAnnotations;

namespace ORMApp.Models
{
    internal class Student
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }
        public int StudentInfoId { get; set; }
        public StudentInfo StudentInfo { get; set; }
    }
}
