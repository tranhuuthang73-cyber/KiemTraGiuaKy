using KiemTraGiuaKy.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KiemTraGiuaKy.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // 1. Seed Roles
            string[] roles = { "ADMIN", "STUDENT" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Users
            var adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "ADMIN");
                }
            }

            var studentEmail = "student@gmail.com";
            var studentUser = await userManager.FindByEmailAsync(studentEmail);
            if (studentUser == null)
            {
                studentUser = new ApplicationUser
                {
                    UserName = studentEmail,
                    Email = studentEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(studentUser, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser, "STUDENT");
                }
            }

            var studentEmail2 = "student2@gmail.com";
            var studentUser2 = await userManager.FindByEmailAsync(studentEmail2);
            if (studentUser2 == null)
            {
                studentUser2 = new ApplicationUser
                {
                    UserName = studentEmail2,
                    Email = studentEmail2,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(studentUser2, "Password123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser2, "STUDENT");
                }
            }

            // 3. Seed Categories
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Công nghệ thông tin" },
                    new Category { Name = "Kinh tế" },
                    new Category { Name = "Ngoại ngữ" }
                };
                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            // 4. Seed Courses
            if (!await context.Courses.AnyAsync())
            {
                var cnttCategory = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Công nghệ thông tin");
                var kinhTeCategory = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Kinh tế");
                var ngoaiNguCategory = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Ngoại ngữ");

                var courses = new List<Course>
                {
                    new Course
                    {
                        Name = "Lập trình ASP.NET Core MVC",
                        Credits = 3,
                        Lecturer = "Nguyễn Văn A",
                        Image = "https://images.unsplash.com/photo-1517694712202-14dd9538aa97?w=500&auto=format&fit=crop&q=60",
                        CategoryId = cnttCategory!.Id
                    },
                    new Course
                    {
                        Name = "Cơ sở dữ liệu SQL Server",
                        Credits = 4,
                        Lecturer = "Trần Thị B",
                        Image = "https://images.unsplash.com/photo-1544383835-bda2bc66a55d?w=500&auto=format&fit=crop&q=60",
                        CategoryId = cnttCategory!.Id
                    },
                    new Course
                    {
                        Name = "Kinh tế vĩ mô",
                        Credits = 3,
                        Lecturer = "Lê Văn C",
                        Image = "https://images.unsplash.com/photo-1611974789855-9c2a0a7236a3?w=500&auto=format&fit=crop&q=60",
                        CategoryId = kinhTeCategory!.Id
                    },
                    new Course
                    {
                        Name = "Tiếng Anh chuyên ngành",
                        Credits = 2,
                        Lecturer = "Phạm Thị D",
                        Image = "https://images.unsplash.com/photo-1456513080510-7bf3a84b82f8?w=500&auto=format&fit=crop&q=60",
                        CategoryId = ngoaiNguCategory!.Id
                    },
                    new Course
                    {
                        Name = "Phân tích và thiết kế hệ thống",
                        Credits = 3,
                        Lecturer = "Hoàng Văn E",
                        Image = "https://images.unsplash.com/photo-1531403009284-440f080d1e12?w=500&auto=format&fit=crop&q=60",
                        CategoryId = cnttCategory!.Id
                    },
                    new Course
                    {
                        Name = "Marketing căn bản",
                        Credits = 3,
                        Lecturer = "Đỗ Thị F",
                        Image = "https://images.unsplash.com/photo-1460925895917-afdab827c52f?w=500&auto=format&fit=crop&q=60",
                        CategoryId = kinhTeCategory!.Id
                    }
                };
                await context.Courses.AddRangeAsync(courses);
                await context.SaveChangesAsync();
            }

            // 5. Seed Enrollments
            if (!await context.Enrollments.AnyAsync() && studentUser != null)
            {
                var courses = await context.Courses.Take(2).ToListAsync();
                foreach (var course in courses)
                {
                    await context.Enrollments.AddAsync(new Enrollment
                    {
                        UserId = studentUser.Id,
                        CourseId = course.Id,
                        EnrollDate = DateTime.Now.AddDays(-2)
                    });
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
