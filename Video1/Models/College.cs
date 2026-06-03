namespace Video1.Models
{
    public class College
    {
        public static List<Student> Students { get; set; } = new List<Student>
        { new Student { id = 1, Name = "keyur pathar", Email = "keyur@gmail.com", Address = "surat"},
          new Student { id = 2, Name = "nil patel", Email = "nil@gmail.com", Address = "varachha" }
        }; 
    }
}
