using System.ComponentModel.DataAnnotations;

namespace Students.Models
{
    public class StudentDomainModel
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Vui lòng không để trống tên")]
        public string StudentName { get; set; }

        [Required(ErrorMessage="Vui lòng không để trống giới tính")]
        public int StudentGenderId { get; set; }

        [Required(ErrorMessage = "Vui lòng không để trống email")]
        public string StudentEmail { get; set; }

        [Required(ErrorMessage = "Vui lòng không để trống SĐT")]
        public string StudentPhone { get; set; }
        public Nullable<decimal> StudentGPA { get; set; }
        public Nullable<int> StudentBirthYear { get; set; }


    }
}
