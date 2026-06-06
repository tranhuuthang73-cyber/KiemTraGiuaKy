using KiemTraGiuaKy.Models;
using Microsoft.AspNetCore.Identity;
using KiemTraGiuaKy.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KiemTraGiuaKy.Models
{
    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        // Khóa ngoại trỏ về AspNetUsers của Identity (mặc định Id là string)
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        // Khóa ngoại trỏ về Course
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public DateTime EnrollDate { get; set; } = DateTime.Now;
    }
}