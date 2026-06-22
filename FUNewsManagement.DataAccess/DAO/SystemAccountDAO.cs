using FUNewsManagement.DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace FUNewsManagement.DataAccess.DAO
{
    public class SystemAccountDAO
    {
        private readonly FUNewsManagementContext _context = new FUNewsManagementContext();

        // Lấy thông tin tài khoản theo ID
        public SystemAccount GetAccountById(short id)
        {
            return _context.SystemAccounts.AsNoTracking().FirstOrDefault(a => a.AccountId == id);
        }

        public bool IsEmailExists(string email, short currentAccountId)
        {
            return _context.SystemAccounts.Any(a => a.AccountEmail == email && a.AccountId != currentAccountId);
        }

        public void UpdateProfile(SystemAccount account)
        {
            try
            {
                _context.ChangeTracker.Clear();

                var existing = _context.SystemAccounts.FirstOrDefault(a => a.AccountId == account.AccountId);
                if (existing != null)
                {
                    // 1. Cập nhật tên mới
                    existing.AccountName = account.AccountName;

                    // 2. Cập nhật Email mới
                    existing.AccountEmail = account.AccountEmail;

                    // 3. Giữ nguyên mật khẩu nếu không truyền từ Form chính
                    if (!string.IsNullOrWhiteSpace(account.AccountPassword))
                    {
                        existing.AccountPassword = account.AccountPassword;
                    }

                    _context.SaveChanges();
                }
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }
        }

        public SystemAccount GetAccountByEmail(string email)
        {
            return _context.SystemAccounts.AsNoTracking().FirstOrDefault(a => a.AccountEmail == email);
        }

        // 1. Lấy toàn bộ tài khoản trong DB
        public List<SystemAccount> GetAllAccounts()
        {
            return _context.SystemAccounts.AsNoTracking().ToList();
        }

        // 2. Thêm mới tài khoản
        public void AddAccount(SystemAccount account)
        {
            _context.ChangeTracker.Clear();
            _context.SystemAccounts.Add(account);
            _context.SaveChanges();
            _context.ChangeTracker.Clear();
        }

        // 3. Cập nhật tài khoản
        public void UpdateAccount(SystemAccount account)
        {
            _context.ChangeTracker.Clear();
            var existing = _context.SystemAccounts.FirstOrDefault(a => a.AccountId == account.AccountId);
            if (existing != null)
            {
                existing.AccountName = account.AccountName;
                existing.AccountEmail = account.AccountEmail;
                existing.AccountRole = account.AccountRole;

                if (!string.IsNullOrWhiteSpace(account.AccountPassword))
                {
                    existing.AccountPassword = account.AccountPassword;
                }

                _context.SaveChanges();
            }
            _context.ChangeTracker.Clear();
        }

        // 4. Xóa tài khoản
        public void DeleteAccount(short id)
        {
            _context.ChangeTracker.Clear();
            var account = _context.SystemAccounts.FirstOrDefault(a => a.AccountId == id);
            if (account != null)
            {
                _context.SystemAccounts.Remove(account);
                _context.SaveChanges();
            }
            _context.ChangeTracker.Clear();
        }

        
    }
}