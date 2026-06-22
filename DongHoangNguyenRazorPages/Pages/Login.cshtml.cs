using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;

namespace DongHoangNguyenRazorPages.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ISystemAccountService _accountService;
        private readonly IConfiguration _configuration;
        public LoginModel(ISystemAccountService accountService, IConfiguration configuration)
        {
            _accountService = accountService;
            _configuration = configuration;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;
        [BindProperty]
        public string Password { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // Chạy khi gọi trang bằng phương thức GET
        }

        public IActionResult OnPost()
        {
            // 1. Kiểm tra tài khoản Admin từ appsettings.json
            var adminEmail = _configuration["AdminAccount:Email"];
            var adminPassword = _configuration["AdminAccount:Password"];

            if (Email == adminEmail && Password == adminPassword)
            {
                HttpContext.Session.SetString("Email", adminEmail);
                HttpContext.Session.SetString("Role", "Admin");
                HttpContext.Session.SetString("UserName", "Administrator");

                // Đổi hướng sang trang quản lý tài khoản của Admin (Ví dụ: Pages/Account/Index.cshtml)
                return RedirectToPage("/Admin/AccountManagement");
            }

            // 2. Kiểm tra tài khoản User dưới DB
            var account = _accountService.Login(Email, Password);
            if (account != null)
            {
                HttpContext.Session.SetInt32("UserId", account.AccountId);
                HttpContext.Session.SetString("Email", account.AccountEmail ?? "");
                HttpContext.Session.SetString("UserName", account.AccountName ?? "");
                HttpContext.Session.SetInt32("Role", account.AccountRole ?? 0);

                // Nếu là Lecturer hoặc Staff, chuyển sang trang xem tin tức (Ví dụ: Pages/LecturerNews/Index.cshtml)
                if (account.AccountRole == 2)
                {
                    return RedirectToPage("/News/Index");
                }

                // Nếu là Staff, chuyển sang trang quản lý tin tức (Ví dụ: Pages/NewsArticle/Index.cshtml)
                return RedirectToPage("/NewsArticle/Index");
            }

            // Nếu thất bại, hiển thị lỗi và nạp lại trang Login hiện tại
            ErrorMessage = "Sai tài khoản hoặc mật khẩu!";
            return Page();
        }

        public IActionResult OnGetLogout()
        {
            // Xóa sạch dữ liệu phiên đăng nhập cũ
            HttpContext.Session.Clear();

            // Quay trở về lại trang đăng nhập ban đầu
            return RedirectToPage("/Login");
        }
    }
}