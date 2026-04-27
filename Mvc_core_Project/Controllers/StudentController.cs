using Microsoft.AspNetCore.Mvc;
using System.Data;
using Microsoft.Data.SqlClient;
using Mvc_core_Project.Models;


namespace Mvc_core_Project.Controllers
{
    public class StudentController : Controller
    {
        private readonly IConfiguration _config;
        public StudentController(IConfiguration config)
        {
            _config = config;
        }
        SqlConnection Getcon()
        {
            return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
        }
        public IActionResult Index()
        {
            List<Student> list = new List<Student>();
            using (SqlConnection con = Getcon())
            {
                SqlCommand cmd = new SqlCommand("sp_GetStudents", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Student
                    {
                        StudentId = Convert.ToInt32(dr["Id"]),
                        Name = dr["StudentName"].ToString(),
                        Email = dr["Email"].ToString(),
                        Course = dr["Course"].ToString(),
                        EnrollmentDate = (DateTime)dr["EnrolmentDate"]
                    });
                }
            }
            return View(list);
        }
        public IActionResult Create(Student s)
        {
            if (!ModelState.IsValid) return View(s);

            using (SqlConnection con = Getcon())
            {
                SqlCommand cmd = new SqlCommand("sp_AddStudents", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StudentName", s.Name);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Course", s.Course);
                cmd.Parameters.AddWithValue("@EnrollmentDate", s.EnrollmentDate ?? (object)DBNull.Value);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            Student s = new Student();
            using(SqlConnection con = Getcon())
            {
                SqlCommand cmd = new SqlCommand("Sp_GetStudentById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@StudentId", id);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    s.StudentId = (int)dr["Id"];
                    s.Name = dr["StudentName"].ToString();
                    s.Email = dr["Email"].ToString();
                    s.Course = dr["Course"].ToString();
                    s.EnrollmentDate = (DateTime)dr["EnrolmentDate"];
                }
            }
            return View(s);
        }
        public IActionResult Edit(int id) => Details(id);

        [HttpPost]
        public IActionResult Edit(Student s)
        {
            if (!ModelState.IsValid) return View(s);

            using (SqlConnection con = Getcon())
            {
                SqlCommand cmd = new SqlCommand("Sp_UpdateStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Id", s.StudentId);
                cmd.Parameters.AddWithValue("@StudentName", s.Name);
                cmd.Parameters.AddWithValue("@Email", s.Email);
                cmd.Parameters.AddWithValue("@Course", s.Course);
                cmd.Parameters.AddWithValue("@EnrollmentDate", s.EnrollmentDate);

                con.Open();
                cmd.ExecuteNonQuery();

            }
            return RedirectToAction("Index");
        }
        public IActionResult Delete(int id) => Details(id);
        [HttpPost,ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            using (SqlConnection con = Getcon())
            {
                SqlCommand cmd = new SqlCommand("Sp_DeleteStudents", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("Index");
        }
         
    }
}
