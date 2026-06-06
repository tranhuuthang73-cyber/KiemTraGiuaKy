using KiemTraGiuaKy.Models;
using System.ComponentModel.DataAnnotations;

namespace KiemTraGiuaKy.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<Course> Courses { get; set; }
    }
}
