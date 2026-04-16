using Microsoft.AspNetCore.Mvc;
using StudentEnrollmentApp.DAL;
using StudentEnrollmentApp.Models;

namespace StudentEnrollmentApp.Controllers
{
    public class CoursesController : Controller
    {
        private readonly CourseRepo _courseRepo;
        public CoursesController(CourseRepo courseRepo)
        {
            _courseRepo = courseRepo;
        }
        // -------------------------------------------------------
        // READ: List all courses (with optional search)
        // GET: /Courses
        // GET: /Courses?search=Web
        // -------------------------------------------------------
        public ActionResult Index(string search)
        {
            ViewBag.Search = search;
            var courses = _courseRepo.GetCourses(search);
            return View(courses);
        }

        // -------------------------------------------------------
        // CREATE: Show form
        // GET: /Courses/Create
        // -------------------------------------------------------
        public ActionResult Create()
        {
            return View(new Courses {CourseName="" });
        }

        // CREATE: Handle submission (SP rolls back on duplicate name)
        // POST: /Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Courses course)
        {
            if (!ModelState.IsValid)
                return View(course);

            var (success, message) = _courseRepo.AddCourses(course);
            if (!success)
            {
                ModelState.AddModelError("CourseName", message);
                return View(course);
            }

            TempData["Success"] = message;
            return RedirectToAction("Index");
        }

        // -------------------------------------------------------
        // UPDATE: Show edit form
        // GET: /Courses/Edit/5
        // -------------------------------------------------------
        public ActionResult Edit(int id)
        {
            var course = _courseRepo.GetCourseByID(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // UPDATE: Handle submission
        // POST: /Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Courses course)
        {
            if (!ModelState.IsValid)
                return View(course);

            var (success, message) = _courseRepo.UpdateCourses(course);
            if (!success)
            {
                ModelState.AddModelError("CourseName", message);
                return View(course);
            }

            TempData["Success"] = message;
            return RedirectToAction("Index");
        }

        // -------------------------------------------------------
        // DELETE: Confirm page
        // GET: /Courses/Delete/5
        // -------------------------------------------------------
        public ActionResult Delete(int id)
        {
            var course = _courseRepo.GetCourseByID(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // DELETE: Confirm action (SP prevents if students enrolled)
        // POST: /Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var (success, message) = _courseRepo.DeleteCourse(id);
            TempData[success ? "Success" : "Error"] = message;
            return RedirectToAction("Index");
        }
    }
}
