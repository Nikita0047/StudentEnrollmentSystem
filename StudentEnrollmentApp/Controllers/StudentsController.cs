using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using StudentEnrollmentApp.DAL;
using StudentEnrollmentApp.Models;
using System.Text;

namespace StudentEnrollmentApp.Controllers
{
    public class StudentsController : Controller
    {
        private readonly StudentRepo _studentRepo;
        private readonly CourseRepo _courseRepo;

        public StudentsController(StudentRepo studentRepo, CourseRepo courseRepo)
        {
            _studentRepo = studentRepo;
            _courseRepo = courseRepo;
        }

        // -------------------------------------------------------
        // READ: List all students (with optional search)
        // GET: /Students
        // GET: /Students?search=Smith
        // -------------------------------------------------------
        public ActionResult Index(string search)
        {
            ViewBag.Search = search;
            var students = _studentRepo.GetStudents(search);
            return View(students);
        }

        // -------------------------------------------------------
        // CREATE: Show form
        // GET: /Students/Create
        // -------------------------------------------------------
        public ActionResult Create()
        {
            PopulateCourseDropdown();
            return View(new Students{ FirstName = "", LastName = "" });
        }

        // CREATE: Handle form submission
        // POST: /Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Students student)
        {
            if (!ModelState.IsValid)
            {
                PopulateCourseDropdown();
                return View(student);
            }

            var (success, message) = _studentRepo.AddStudent(student);
            if (!success)
            {
                ModelState.AddModelError("Email", message);
                PopulateCourseDropdown();
                return View(student);
            }

            TempData["Success"] = message;
            return RedirectToAction("Index");
        }

        // -------------------------------------------------------
        // UPDATE: Show edit form
        // GET: /Students/Edit/5
        // -------------------------------------------------------
        public ActionResult Edit(int id)
        {
            var student = _studentRepo.GetStudentByID(id);
            if (student == null) return NotFound();

            PopulateCourseDropdown(student.CourseID);
            return View(student);
        }

        // UPDATE: Handle form submission
        // POST: /Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Students student)
        {
            if (!ModelState.IsValid)
            {
                PopulateCourseDropdown(student.CourseID);
                return View(student);
            }

            var (success, message) = _studentRepo.UpdateStudent(student);
            if (!success)
            {
                ModelState.AddModelError("Email", message);
                PopulateCourseDropdown(student.CourseID);
                return View(student);
            }

            TempData["Success"] = message;
            return RedirectToAction("Index");
        }

        // -------------------------------------------------------
        // DELETE: Confirm page
        // GET: /Students/Delete/5
        // -------------------------------------------------------
        public ActionResult Delete(int id)
        {
            var student = _studentRepo.GetStudentByID(id);
            if (student == null) return NotFound();
            return View(student);
        }

        // DELETE: Confirm action
        // POST: /Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var (success, message) = _studentRepo.DeleteStudent(id);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction("Index");
        }

        // -------------------------------------------------------
        // SECTION 4: Advanced Search + CSV Export
        // GET: /Students/Search
        // -------------------------------------------------------
        public ActionResult Search(string emailDomain, string courseName,
                                   int? minCredits, int? maxCredits, string exportCsv)
        {
            var results = new List<Students>();

            bool hasFilter = !string.IsNullOrEmpty(emailDomain)
                          || !string.IsNullOrEmpty(courseName)
                          || minCredits.HasValue || maxCredits.HasValue;

            if (hasFilter)
            {
                results = _studentRepo.SearchStudents(emailDomain, courseName, minCredits, maxCredits);

                // Export to CSV
                if (!string.IsNullOrEmpty(exportCsv))
                {
                    return ExportToCsv(results);
                }
            }

            ViewBag.EmailDomain = emailDomain;
            ViewBag.CourseName = courseName;
            ViewBag.MinCredits = minCredits;
            ViewBag.MaxCredits = maxCredits;
            ViewBag.HasFilter = hasFilter;

            return View(results);
        }

        // -------------------------------------------------------
        // Private helper: CSV export
        // -------------------------------------------------------
        private FileContentResult ExportToCsv(List<Students> students)
        {
            var sb = new StringBuilder();
            sb.AppendLine("StudentID,FirstName,LastName,Email,CourseName,Credits");

            foreach (var s in students)
            {
                sb.AppendLine($"{s.StudentID},\"{s.FirstName}\",\"{s.LastName}\"," +
                              $"\"{s.Email}\",\"{s.CourseName}\",{s.Credits}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()),
                        "text/csv",
                        $"students_export_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }

        // -------------------------------------------------------
        // Private helper: Populate courses dropdown
        // -------------------------------------------------------
        private void PopulateCourseDropdown(int? selectedCourseID = null)
        {
            var courses = _courseRepo.GetAllForDropdown();
            ViewBag.CourseID = new SelectList(courses, "CourseID", "CourseName", selectedCourseID);
        }
    }
}
