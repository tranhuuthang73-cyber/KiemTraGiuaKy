using KiemTraGiuaKy.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace KiemTraGiuaKy.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Tích hợp Tìm kiếm (searchString) và Phân trang (page)
        public async Task<IActionResult> Index(string searchString, int page = 1)
        {
            int pageSize = 5; // Yêu cầu mỗi trang 5 học phần

            var courses = from c in _context.Courses select c;

            // Xử lý tìm kiếm (Câu 8)
            if (!string.IsNullOrEmpty(searchString))
            {
                courses = courses.Where(c => c.Name.Contains(searchString));
            }

            // Đếm tổng số lượng để tính số trang
            int totalCourses = await courses.CountAsync();
            int totalPages = (int)Math.Ceiling(totalCourses / (double)pageSize);

            // Xử lý phân trang: Skip và Take (Câu 1)
            var pagedCourses = await courses
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Lấy danh sách ID các học phần sinh viên đã đăng ký (nếu đã đăng nhập)
            var enrolledCourseIds = new List<int>();
            if (User.Identity != null && User.Identity.IsAuthenticated && User.IsInRole("STUDENT"))
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    enrolledCourseIds = await _context.Enrollments
                        .Where(e => e.UserId == user.Id)
                        .Select(e => e.CourseId)
                        .ToListAsync();
                }
            }

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SearchString = searchString;
            ViewBag.EnrolledCourseIds = enrolledCourseIds;

            return View(pagedCourses);
        }
    }
}