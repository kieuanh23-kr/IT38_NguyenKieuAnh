using Microsoft.AspNetCore.Mvc;
using Students.Models;

namespace Students.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentRepo _studentRepo;
        public StudentController()
        {
            _studentRepo = new StudentRepo();
        }

        [HttpGet]
        [Route("Student")]
        [Route("Student/Index")]
        public IActionResult Index()
        {
            var StudenDomaintList = _studentRepo.Student_List();
            var StudentViewModelList = StudenDomaintList.Select(s => new StudentViewModel
            {
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                StudentGenderId = s.StudentGenderId,
                StudentEmail = s.StudentEmail,
                StudentPhone = s.StudentPhone,
                StudentGPA = s.StudentGPA,
                StudentBirthYear = s.StudentBirthYear
            }).ToList();
            return View(StudentViewModelList);
        }
    }
}
