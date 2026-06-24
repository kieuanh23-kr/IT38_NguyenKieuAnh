using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace Students.Models
{
    public class StudentViewModel
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int StudentGenderId { get; set; }
        public string StudentEmail { get; set; }
        public string StudentPhone { get; set; }
        public Nullable<decimal> StudentGPA { get; set; }
        public Nullable<int> StudentBirthYear { get; set; }

        public String StudentGender
        {
            get
            {
                if (StudentGenderId == 1)
                {
                    return "Nam";
                }
                else if (StudentGenderId == 0)
                {
                    return "Nữ";
                }
                else
                {
                    return "Khác";
                }
            }
        }

        public String StudentRank
        {
            get {                 
                if (StudentGPA >= ((decimal)(3.6)))
                {
                    return "Xuất sắc";
                }
                else if (StudentGPA >= ((decimal)(3.2)))
                {
                    return "Giỏi";
                }
                else if (StudentGPA >= ((decimal)(2.5)))
                {
                    return "Khá";
                }
                else if (StudentGPA >= ((decimal)(2.0)))
                {
                    return "Trung bình";
                }
                else
                {
                    return "Yếu";
                }
            }
        }
        public string StudentRankColor
        {
            get
            {
                if (StudentGPA >= ((decimal)(3.6)))
                {
                    return "Green";
                }
                else if (StudentGPA >= ((decimal)(3.2)))
                {
                    return "Blue";
                }
                else if (StudentGPA >= ((decimal)(2.5)))
                {
                    return "Orange";
                }
                else if (StudentGPA >= ((decimal)(2.0)))
                {
                    return "Red";
                }
                else
                {
                    return "Gray";
                }
            }
        }
    }
}
