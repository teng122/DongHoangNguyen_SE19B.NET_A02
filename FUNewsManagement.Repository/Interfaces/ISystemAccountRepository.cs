using FUNewsManagement.DataAccess.Models;

namespace FUNewsManagement.Repository.Interfaces;

public interface ISystemAccountRepository
{
    SystemAccount? Login(
        string email,
        string password);
    SystemAccount GetAccountById(short id);
    void UpdateProfile(SystemAccount account);
    SystemAccount GetAccountByEmail(string email);
    List<SystemAccount> GetAllAccounts();
    void AddAccount(SystemAccount account);
    void UpdateAccount(SystemAccount account);
    void DeleteAccount(short id);
    bool IsEmailExists(string email, short currentAccountId);
}