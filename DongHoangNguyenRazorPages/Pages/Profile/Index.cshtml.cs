using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DongHoangNguyenRazorPages.Pages.Profile
{
    public class IndexModel : PageModel
    {
        private readonly ISystemAccountService _accountService;

        public IndexModel(ISystemAccountService accountService)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public SystemAccount AccountForm { get; set; } = new();

        public string RoleName { get; set; } = string.Empty;

        // Tải thông tin tài khoản đang đăng nhập từ Session lên Form
        public IActionResult OnGet()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToPage("/Login");
            }

            // Gọi hàm lấy tài khoản từ Service (hoặc thông qua repo/DAO) theo ID
            var account = _accountService.GetAccountById((short)userId.Value);
            if (account == null)
            {
                return RedirectToPage("/Login");
            }

            AccountForm = account;

            // Chuyển mã Role thành chuỗi chữ hiển thị rõ ràng cho người dùng
            RoleName = AccountForm.AccountRole switch
            {
                1 => "Staff",
                2 => "Lecturer",
                3 => "Admin",
                _ => "User"
            };

            return Page();
        }

        // Xử lý nút: Save Profile (Chỉ cập nhật Họ tên & Email)
        public IActionResult OnPostUpdateInfo()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Login");

            // 1. Kiểm tra nghiệp vụ: Check trùng Email với tài khoản khác trong hệ thống
            bool emailExists = _accountService.IsEmailExists(AccountForm.AccountEmail, (short)userId.Value);
            if (emailExists)
            {
                TempData["MsgError"] = "This email is already in use by another account!";
                return RedirectToPage();
            }

            // 2. Lấy lại bản ghi gốc từ DB để tránh làm mất mật khẩu cũ
            var existing = _accountService.GetAccountById((short)userId.Value);
            if (existing != null)
            {
                existing.AccountName = AccountForm.AccountName;
                existing.AccountEmail = AccountForm.AccountEmail;

                // Thực hiện gọi hàm UpdateProfile của DAO
                _accountService.UpdateProfile(existing);
                TempData["MsgSuccess"] = "Profile information updated successfully!";

                // Cập nhật lại họ tên hiển thị trên thanh điều hướng layout nếu cần
                HttpContext.Session.SetString("UserName", existing.AccountName);
            }

            return RedirectToPage();
        }

        // Xử lý nút bên trong Popup: Change Password
        public IActionResult OnPostChangePassword(string NewPassword, string ConfirmPassword)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToPage("/Login");

            // Kiểm tra tính hợp lệ phía Server
            if (string.IsNullOrWhiteSpace(NewPassword) || NewPassword != ConfirmPassword)
            {
                TempData["MsgError"] = "Password update failed. Passwords do not match!";
                return RedirectToPage();
            }

            var existing = _accountService.GetAccountById((short)userId.Value);
            if (existing != null)
            {
                // Gán mật khẩu mới tinh vào trường AccountPassword
                existing.AccountPassword = NewPassword;

                // Gọi hàm của DAO để update
                _accountService.UpdateProfile(existing);
                TempData["MsgSuccess"] = "Your password has been changed successfully!";
            }

            return RedirectToPage();
        }
    }
}