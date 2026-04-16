using Microsoft.Data.SqlClient;
using StudentEnrollmentApp.Models;
using System.Data;

namespace StudentEnrollmentApp.DAL
{
    public class CourseRepo
    {
        private readonly string _connectionString;

        public CourseRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

       

        // -------------------------------------------------------
        // READ - Get all courses (with optional name search)
        // -------------------------------------------------------
        public List<Courses> GetCourses(string searchCoursesName = null)
        {
            var courses = new List<Courses>();

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetCourses", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
               

                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        courses.Add(new Courses
                        {
                            CourseID = (int)dr["CourseID"],
                            CourseName = dr["CourseName"].ToString(),
                            Credits = (int)dr["Credits"],
                            EnrolledCount = (int)dr["EnrolledCount"]
                        });
                    }
                }
            }
            return courses;
        }

        // -------------------------------------------------------
        // READ - Get single course by ID
        // -------------------------------------------------------
        public Courses GetCourseByID(int courseID)
        {
            Courses course = null;

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT CourseID, CourseName, Credits, " +
                "(SELECT COUNT(*) FROM Students WHERE CourseID = @CourseID) AS EnrolledCount " +
                "FROM Courses WHERE CourseID = @CourseID", con))
            {
                cmd.Parameters.AddWithValue("@CourseID", courseID);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        course = new Courses
                        {
                            CourseID = (int)dr["CourseID"],
                            CourseName = dr["CourseName"].ToString(),
                            Credits = (int)dr["Credits"],
                            EnrolledCount = (int)dr["EnrolledCount"]
                        };
                    }
                }
            }
            return course;
        }

        // -------------------------------------------------------
        // CREATE  (with transaction/rollback via sp_AddCourses)
        // -------------------------------------------------------
        public (bool success, string message) AddCourses(Courses course)
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_AddCourse", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CourseName", course.CourseName);
                    cmd.Parameters.AddWithValue("@Credits", course.Credits);
                    con.Open();
                    cmd.ExecuteScalar();
                }
                return (true, "Courses added successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        // -------------------------------------------------------
        // UPDATE
        // -------------------------------------------------------
        public (bool success, string message) UpdateCourses(Courses course)
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_UpdateCourse", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CourseID", course.CourseID);
                    cmd.Parameters.AddWithValue("@CourseName", course.CourseName);
                    cmd.Parameters.AddWithValue("@Credits", course.Credits);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return (true, "Courses updated successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        // -------------------------------------------------------
        // DELETE  (SP prevents deletion if students enrolled)
        // -------------------------------------------------------
        public (bool success, string message) DeleteCourse(int courseID)
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_DeleteCourse", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CourseID", courseID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return (true, "Courses deleted successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        // -------------------------------------------------------
        // Helper: Get all courses as SelectList items
        // -------------------------------------------------------
        public List<Courses> GetAllForDropdown()
        {
            return GetCourses();
        }
    }
}
