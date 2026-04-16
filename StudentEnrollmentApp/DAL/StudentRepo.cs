using Microsoft.Data.SqlClient;
using StudentEnrollmentApp.Models;
using System.Data;
using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace StudentEnrollmentApp.DAL
{
    public class StudentRepo
    {
        private readonly string _connectionString;

        public StudentRepo(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
        }

        // -------------------------------------------------------
        // READ - Get all students (with optional last name search)
        // -------------------------------------------------------
        public List<Students> GetStudents(string searchLastName = null)
        {
            var students = new List<Students>();

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_GetStudents", con))
            {
                
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchLastName",
                    string.IsNullOrEmpty(searchLastName) ? (object)DBNull.Value : searchLastName);

                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        students.Add(MapStudent(dr));
                    }
                }
            }
            return students;
        }

        // -------------------------------------------------------
        // READ - Get single student by ID
        // -------------------------------------------------------
        public Students GetStudentByID(int studentID)
        {
            Students student = null;

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(
                "SELECT s.StudentID, s.FirstName, s.LastName, s.Email, s.CourseID, " +
                "ISNULL(c.CourseName,'Not Enrolled') AS CourseName, c.Credits " +
                "FROM Students s LEFT JOIN Courses c ON s.CourseID = c.CourseID " +
                "WHERE s.StudentID = @StudentID", con))
            {
                cmd.Parameters.AddWithValue("@StudentID", studentID);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        student = MapStudent(dr);
                }
            }
            return student;
        }

        // -------------------------------------------------------
        // CREATE
        // -------------------------------------------------------
        public (bool success, string message) AddStudent(Students student)
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_AddStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", student.LastName);
                    cmd.Parameters.AddWithValue("@Email", student.Email);
                    cmd.Parameters.AddWithValue("@CourseID",
                        student.CourseID.HasValue ? (object)student.CourseID.Value : DBNull.Value);

                    con.Open();
                    cmd.ExecuteScalar();
                }
                return (true, "Student added successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        // -------------------------------------------------------
        // UPDATE  (with rollback via sp_UpdateStudent)
        // -------------------------------------------------------
        public (bool success, string message) UpdateStudent(Students student)
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_UpdateStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentID", student.StudentID);
                    cmd.Parameters.AddWithValue("@FirstName", student.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", student.LastName);
                    cmd.Parameters.AddWithValue("@Email", student.Email);
                    cmd.Parameters.AddWithValue("@CourseID",
                        student.CourseID.HasValue ? (object)student.CourseID.Value : DBNull.Value);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return (true, "Student updated successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        // -------------------------------------------------------
        // DELETE
        // -------------------------------------------------------
        public (bool success, string message) DeleteStudent(int studentID)
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_DeleteStudent", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@StudentID", studentID);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return (true, "Student deleted successfully.");
            }
            catch (SqlException ex)
            {
                return (false, ex.Message);
            }
        }

        // -------------------------------------------------------
        // SEARCH (Section 4 Advanced)
        // -------------------------------------------------------
        public List<Students> SearchStudents(string emailDomain = null, string courseName = null,
                                            int? minCredits = null, int? maxCredits = null)
        {
            var students = new List<Students>();

            using (var con = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand("sp_SearchStudents", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmailDomain",
                    string.IsNullOrEmpty(emailDomain) ? (object)DBNull.Value : emailDomain);
                cmd.Parameters.AddWithValue("@CourseName",
                    string.IsNullOrEmpty(courseName) ? (object)DBNull.Value : courseName);
                cmd.Parameters.AddWithValue("@MinCredits",
                    minCredits.HasValue ? (object)minCredits.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@MaxCredits",
                    maxCredits.HasValue ? (object)maxCredits.Value : DBNull.Value);

                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        students.Add(MapStudent(dr));
                }
            }
            return students;
        }

        // -------------------------------------------------------
        // Private helper: map DataReader row to Student object
        // -------------------------------------------------------
        private Students MapStudent(SqlDataReader dr)
        {
            return new Students
            {
                StudentID = (int)dr["StudentID"],
                FirstName = dr["FirstName"].ToString(),
                LastName = dr["LastName"].ToString(),
                Email = dr["Email"].ToString(),
               
                CourseName = dr["CourseName"] == DBNull.Value ? null : dr["CourseName"].ToString(),
                Credits = dr["Credits"] == DBNull.Value ? (int?)null : (int)dr["Credits"]
            };
        }
    }
}
