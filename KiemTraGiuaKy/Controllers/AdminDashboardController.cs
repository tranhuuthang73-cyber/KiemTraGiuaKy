using KiemTraGiuaKy.Data;
using KiemTraGiuaKy.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace KiemTraGiuaKy.Controllers
{
    [Authorize(Roles = "ADMIN")]
    [Route("admin")]
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /admin
        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var totalCourses = await _context.Courses.CountAsync();
            var totalEnrollments = await _context.Enrollments.CountAsync();

            // Lấy RoleId của STUDENT
            var studentRoleId = await _context.Roles
                .Where(r => r.Name == "STUDENT")
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            // Đếm số lượng User có Role là STUDENT
            var totalStudents = 0;
            if (studentRoleId != null)
            {
                totalStudents = await _context.UserRoles
                    .CountAsync(ur => ur.RoleId == studentRoleId);
            }

            // Lấy 5 lượt đăng ký gần nhất để hiển thị trực quan
            var recentEnrollments = await _context.Enrollments
                .Include(e => e.Course)
                .Include(e => e.User)
                .OrderByDescending(e => e.EnrollDate)
                .Take(5)
                .ToListAsync();

            ViewBag.TotalCourses = totalCourses;
            ViewBag.TotalStudents = totalStudents;
            ViewBag.TotalEnrollments = totalEnrollments;

            return View(recentEnrollments);
        }
    }
}
