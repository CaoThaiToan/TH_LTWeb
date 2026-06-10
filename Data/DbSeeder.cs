using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using BaiTapThucHanh.Models;
using System.Linq;
using System.Threading.Tasks;

namespace BaiTapThucHanh.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider serviceProvider)
        {
            // Lấy các dịch vụ từ hệ thống
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = serviceProvider.GetRequiredService<AppDbContext>();

            // 1. Tạo vai trò Admin nếu chưa tồn tại dưới DB
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // 2. Tạo tài khoản Admin mẫu
            string adminEmail = "admin@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                // Tạo User với mật khẩu mẫu là Admin@123
                var createAdmin = await userManager.CreateAsync(newAdmin, "Admin@123");
                if (createAdmin.Succeeded)
                {
                    // Gán quyền Admin cho tài khoản này
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }

            // 3. Tự động thêm một số danh mục mẫu nếu bảng Categories đang trống
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Điện thoại" },
                    new Category { Name = "Laptop" },
                    new Category { Name = "Phụ kiện" },
                    new Category { Name = "Âm thanh" }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}