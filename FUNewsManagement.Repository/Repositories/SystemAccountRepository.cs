using FUNewsManagement.DataAccess.DAO;
using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;

namespace FUNewsManagement.Repository.Repositories;

public class SystemAccountRepository : ISystemAccountRepository
{
    private readonly FUNewsManagementContext _context;
    private readonly SystemAccountDAO _accountDAO = new SystemAccountDAO();

    public SystemAccountRepository(
        FUNewsManagementContext context)
    {
        _context = context;
    }

    public SystemAccount? Login(
        string email,
        string password)
    {
        return _context.SystemAccounts
            .FirstOrDefault(x =>
                x.AccountEmail == email
                && x.AccountPassword == password);
    }

    public SystemAccount GetAccountById(short id)
    {
        return _accountDAO.GetAccountById(id);
    }

    public void UpdateProfile(SystemAccount account)
    {
        _accountDAO.UpdateProfile(account);
    }

    public SystemAccount GetAccountByEmail(string email)
    {
        return _accountDAO.GetAccountByEmail(email);
    }

    public bool IsEmailExists(string email, short currentAccountId)
    {
        return _accountDAO.IsEmailExists(email, currentAccountId);
    }

    public List<SystemAccount> GetAllAccounts()
    {
        return _accountDAO.GetAllAccounts();
    }

    public void AddAccount(SystemAccount account)
    {
        _accountDAO.AddAccount(account);
    }

    public void UpdateAccount(SystemAccount account)
    {
        _accountDAO.UpdateAccount(account);
    }
    public void DeleteAccount(short id)
    {
        _accountDAO.DeleteAccount(id);
    }

    

}