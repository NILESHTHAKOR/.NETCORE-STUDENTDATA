using Student1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Student1.Data;
using System.Data;
using Student1.Model;
using System;

namespace Student1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : Controller
    {
        private readonly IConfiguration _configuration;

        public StudentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }





        [HttpGet]
        public IActionResult GetStudents()
        {
            List<StudentInfo> students = new List<StudentInfo>();

            using (var cn = new SqlConnection(_configuration.GetConnectionString("DefaultString")))
            {
                cn.Open();

                SqlCommand command = new SqlCommand("select * from student", cn);
                command.CommandType = CommandType.Text;

               

                SqlDataReader reader = command.ExecuteReader();


                while (reader.Read())
                {
                    students.Add(new StudentInfo
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Course = reader["Course"].ToString(),
                        City = reader["City"].ToString(),
                        Roll = Convert.ToInt32(reader["Roll"]),
                        path = reader["image"].ToString()
                    });
                }
            }

            return Ok(students);
        }






        [HttpPost("Days")]
        public IActionResult showDay([FromForm] number number) {
        
        
            string day;
            
            

            switch (number.num)
            {
                case 1:
                    day = "Monday";
                    break;
                case 2:
                    day = "Tuesday";
                    break;
                case 3:
                    day = "Wednesday";
                    break;
                case 4:
                    day = "Thursday";
                    break;
                case 5:
                    day = "Friday";
                    break;
                case 6:
                    day = "Saturday";
                    break;
                case 7:
                    day = "Sunday";
                    break;
                default:
                    day = "Invalid input! enter a number between 1 to 7.";
                    break;
         

        }
            return Ok(new { 
               number = number.num,
               Day = day
            
            });
        }





        [HttpPost("Grade")]
        public IActionResult g([FromForm] number number)
        {
            string g;
            int marks=number.num;
            if (marks >= 90)
            {
                g = "Distinction";
            }
            else if (marks >= 75)
            {
                g = "First Class";
            }
            else if (marks >= 60)
            {
                g = "Second Class";
            }
            else if (marks >= 40)
            {
                g = "Pass";
            }
            else
            {
                g = "Fail";
            }
            return Ok(new
            {
                marks = marks,
                Grade = g
            });
        }









        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage([FromForm] StudentModels model)
        {
            if (model.image == null || model.image.Length == 0)
            {
                return BadRequest("Please upload a valid file.");
            }

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(model.image.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest("invalid file.");
            }

            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.image.CopyToAsync(stream);
            }
           
            

            using (SqlConnection con = new SqlConnection(_configuration.GetConnectionString("DefaultString")))
            {
                string query = "INSERT INTO Student (Name, Course, City, Roll,Image) VALUES (@Name, @Course, @City,@Roll, @FilePath)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", model.Name);
                    cmd.Parameters.AddWithValue("@Course", model.Course);
                    cmd.Parameters.AddWithValue("@City", model.City);
                    cmd.Parameters.AddWithValue("@Roll", model.Roll);
                    cmd.Parameters.AddWithValue("@FilePath", "/images/" + fileName);

                    con.Open();
                    await cmd.ExecuteNonQueryAsync();
                    con.Close();
                }
            }

            return Ok(new
            {
                Message = "File uploaded and saved to DB successfully",
                FileName = fileName,
                Path = "/images/" + fileName
            });
        }


    }
}