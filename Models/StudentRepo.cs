namespace Students.Models
{
    public class StudentRepo
    {
        public List<StudentDomainModel> Student_List()
        {
            return new List<StudentDomainModel>
            {
                new StudentDomainModel { StudentId = 1, StudentName = "Nguyễn Kiều Anh", StudentGenderId = 0, 
                    StudentEmail = "kieuanh@email.com", StudentGPA= (decimal)(3.54), StudentBirthYear=2002 },
                new StudentDomainModel { StudentId = 2, StudentName = "Nguyễn Kim Anh", StudentGenderId = 0, 
                    StudentEmail = "kimanh@email.com", StudentGPA= (decimal)(3.5), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 3, StudentName = "Nguyễn Quỳnh Anh", StudentGenderId = 0,
                    StudentEmail = "quanh@email.com", StudentGPA= (decimal)(3.5), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 4, StudentName = "Trần Vũ Phương Chi", StudentGenderId = 0,
                    StudentEmail = "phuongchi@email.com", StudentGPA= (decimal)(3.7), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 5, StudentName = "Vũ Lân Chi", StudentGenderId = 0,
                    StudentEmail = "lanchi@email.com", StudentGPA= (decimal)(3.5), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 6, StudentName = "Nguyễn Thu Hà", StudentGenderId = 0,
                    StudentEmail = "thuha@email.com", StudentGPA= (decimal)(3.7), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 7, StudentName = "Trần Diệu Linh", StudentGenderId = 0,
                    StudentEmail = "linh@email.com", StudentGPA= (decimal)(3.5), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 8, StudentName = "Triệu Thị Nga", StudentGenderId = 0,
                    StudentEmail = "nga@email.com", StudentGPA= (decimal)(3.48), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 9, StudentName = "Hoàng Tiến Minh", StudentGenderId = 1,
                    StudentEmail = "minh@email.com", StudentGPA= (decimal)(3.52), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 10, StudentName = "Bùi Thanh Tâm", StudentGenderId = 0,
                    StudentEmail = "tam@email.com", StudentGPA= (decimal)(3.18), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 11, StudentName = "Trần Mai Thư", StudentGenderId = 0,
                    StudentEmail = "thu@email.com", StudentGPA= (decimal)(3.5), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 12, StudentName = "Trần Huyền Phương", StudentGenderId = 0,
                    StudentEmail = "phuong@email.com", StudentGPA= (decimal)(3.8), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 13, StudentName = "Nguyễn Minh Vương", StudentGenderId = 1,
                    StudentEmail = "vuong@email.com", StudentGPA= (decimal)(2.5), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 14, StudentName = "Lưu Hoàng Vũ", StudentGenderId = 1,
                    StudentEmail = "hoangvu@email.com", StudentGPA= (decimal)(2.0), StudentBirthYear=2002  },
                new StudentDomainModel { StudentId = 15, StudentName = "Hoàng Quốc Duy", StudentGenderId = 1,
                    StudentEmail = "quocduy@email.com", StudentGPA= (decimal)(1.5), StudentBirthYear=2002  },

            };


        }
    }
}
