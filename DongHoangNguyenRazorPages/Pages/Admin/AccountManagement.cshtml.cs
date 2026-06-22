using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces; // Hãy thay đổi theo đúng Namespace Service của bạn
using FUNewsManagement.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DongHoangNguyenRazorPages.Pages.Admin
{
    public class AccountManagementModel : PageModel
    {
        private readonly ISystemAccountService _accountService; // Gọi đến Service xử lý Account của bạn

        public AccountManagementModel(ISystemAccountService accountService)
        {
            _accountService = accountService;
        }

        public IList<SystemAccount> AccountList { get; set; } = default!;

        [BindProperty]
        public SystemAccount InputForm { get; set; } = new();

        // 1. Nạp danh sách Account ban đầu
        public IActionResult OnGet()
        {
            // Kiểm tra quyền: Chỉ cho phép Admin truy cập hệ thống quản trị
            var role = HttpContext.Session.GetString("Role"); // Hoặc GetInt32 tùy thuộc hệ thống session của bạn

            if (role != "Admin")
            {
                return RedirectToPage("/Login");
            }

            LoadData();
            return Page();
        }

        private void LoadData()
        {
            // Gọi xuống tầng Service lấy toàn bộ danh sách trong DB (không gồm tài khoản appsettings json)
            AccountList = _accountService.GetAllAccounts() ?? new List<SystemAccount>();
        }

        // 2. Xử lý chức năng thêm mới tài khoản
        public IActionResult OnPostCreate()
        {
            try
            {
                // Kiểm tra trùng lặp email trước khi thêm mới
                var existing = _accountService.GetAccountByEmail(InputForm.AccountEmail);
                if (existing != null)
                {
                    TempData["Error"] = "This email address is already registered in the system.";
                    LoadData();
                    return Page();
                }

                _accountService.AddAccount(InputForm);
                TempData["Success"] = "Account created successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error when creating account: {ex.Message}";
            }

            return RedirectToPage();
        }

        // 3. Xử lý cập nhật thông tin tài khoản
        public IActionResult OnPostEdit()
        {
            try
            {
                var existing = _accountService.GetAccountById(InputForm.AccountId);
                if (existing == null)
                {
                    TempData["Error"] = "Account not found or has been deleted.";
                    return RedirectToPage();
                }

                // Cập nhật các thông tin cơ bản
                existing.AccountName = InputForm.AccountName;
                existing.AccountEmail = InputForm.AccountEmail;
                existing.AccountRole = InputForm.AccountRole;

                // Nếu người dùng nhập mật khẩu mới thì tiến hành gán, ngược lại giữ nguyên pass cũ
                if (!string.IsNullOrEmpty(InputForm.AccountPassword))
                {
                    existing.AccountPassword = InputForm.AccountPassword;
                }

                _accountService.UpdateAccount(existing);
                TempData["Success"] = "Account updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error when updating account: {ex.Message}";
            }

            return RedirectToPage();
        }

        // 4. Xử lý xóa tài khoản khỏi DB
        public IActionResult OnPostDelete(short id)
        {
            try
            {
                var existing = _accountService.GetAccountById(id);
                if (existing != null)
                {
                    _accountService.DeleteAccount(id);
                    TempData["Success"] = "Account has been deleted successfully.";
                }
                else
                {
                    TempData["Error"] = "Account doesn't exist.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Cannot delete this account. It might be linked to existing news history. Error: {ex.Message}";
            }

            return RedirectToPage();
        }
    }
}