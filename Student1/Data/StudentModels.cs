using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Student1.Data
{
    public class StudentModels
    {

        
        [RegularExpression(@"^[A-Za-z\s'-]+$", ErrorMessage = "Invalid Name Syntax")]
        public required string Name { get; set; }
        [RegularExpression(@"^[A-Za-z\s'-]+$", ErrorMessage = "Invalid City Syntax")]
        public  string? City { get; set; }
        [RegularExpression(@"^[A-Za-z\s'-]+$", ErrorMessage = "Invalid Course Syntax")]
        public string Course { get; set; }
        public required int Roll { get; set; }
        public IFormFile image { get; set; }
    
 
    }
}
