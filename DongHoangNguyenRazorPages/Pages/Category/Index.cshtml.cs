using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StudentNameRazorPages.Pages.Category
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;

        public IndexModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Danh sách hiển thị lên bảng
        public IList<FUNewsManagement.DataAccess.Models.Category> Categories { get; set; } = default!;

        // Lưu từ khóa tìm kiếm
        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; } = string.Empty;

        // Đối tượng ràng buộc dữ liệu cho Form Popup (Thêm/Sửa)
        [BindProperty]
        public FUNewsManagement.DataAccess.Models.Category CategoryForm { get; set; } = new();

        public string MsgError { get; set; } = string.Empty;
        public string MsgSuccess { get; set; } = string.Empty;

        // 1. Tải danh sách & Tìm kiếm (GET)
        public void OnGet()
        {
            var role = HttpContext.Session.GetInt32("Role");
            if (role != 1)
            {
                Response.Redirect("/Login");
                return;
            }

            // Lấy toàn bộ danh sách danh mục từ Service
            var list = _categoryService.GetAll();

            // ĐỐI VỚI TÌM KIẾM: Giữ nguyên logic lọc cũ của bạn
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                list = list.Where(c => c.CategoryName.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)
                                    || c.CategoryDesciption.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            Categories = list;
        }

        // 2. Handler Xử lý Thêm mới (POST)
        public IActionResult OnPostCreate()
        {
            if (!ModelState.IsValid)
            {
                OnGet();
                return Page();
            }

            // Mặc định gán trạng thái Active khi tạo mới
            CategoryForm.IsActive = true;
            _categoryService.Add(CategoryForm);

            return RedirectToPage("./Index");
        }

        // 3. Handler Xử lý Cập nhật (POST)
        public IActionResult OnPostEdit()
        {
            if (CategoryForm.CategoryId == 0)
            {
                return RedirectToPage("./Index");
            }

            var existing = _categoryService.GetById(CategoryForm.CategoryId);
            if (existing != null)
            {
                existing.CategoryName = CategoryForm.CategoryName;
                existing.CategoryDesciption = CategoryForm.CategoryDesciption;
                existing.ParentCategoryId = CategoryForm.ParentCategoryId;
                existing.IsActive = CategoryForm.IsActive;

                _categoryService.Update(existing);
            }

            return RedirectToPage("./Index");
        }

        // 4. Handler Xử lý Xóa (POST)
        public IActionResult OnPostDelete(short id)
        {
            try
            {
                // Kiểm tra điều kiện thực tế (Bạn có thể check ở Service hoặc gọi trực tiếp)
                _categoryService.Delete(id);
                TempData["MsgSuccess"] = "Delete category successfully!";
            }
            catch (Exception ex)
            {
                // Khi DB bắn ngoại lệ Foreign Key (Do danh mục đã có bài viết), catch sẽ bắt được
                TempData["MsgError"] = "Cannot delete this category because it is already linked to news articles!";
            }

            return RedirectToPage("./Index");
        }

        // Bổ sung hàm helper này vào trong IndexModel để tìm tên danh mục cha nhanh chóng
        public string GetParentCategoryName(short? parentId)
        {
            if (parentId == null || parentId == 0) return "None (Root)";

            // Tìm danh mục có ID trùng với ParentCategoryId
            var parent = _categoryService.GetAll().FirstOrDefault(c => c.CategoryId == parentId);
            return parent != null ? parent.CategoryName : "Unknown";
        }
    }
}