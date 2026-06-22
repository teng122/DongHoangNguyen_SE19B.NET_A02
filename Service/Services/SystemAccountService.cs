using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;
using FUNewsManagement.Service.Interfaces;

namespace FUNewsManagement.Service.Services;

public class SystemAccountService
    : ISystemAccountService
{
    private readonly ISystemAccountRepository _repo;

    public SystemAccountService(
        ISystemAccountRepository repo)
    {
        _repo = repo;
    }

    public SystemAccount? Login(
        string email,
        string password)
    {
        return _repo.Login(
            email,
            password);
    }

    public SystemAccount GetAccountById(short id)
    {
        return _repo.GetAccountById(id);
    }

    public void UpdateProfile(SystemAccount account)
    {
        _repo.UpdateProfile(account);
    }

    public SystemAccount GetAccountByEmail(string email)
    {
        return _repo.GetAccountByEmail(email);
    }

    public List<SystemAccount> GetAllAccounts()
    {
        return _repo.GetAllAccounts();
    }

    public void AddAccount(SystemAccount account)
    {
        _repo.AddAccount(account);
    }

    public void UpdateAccount(SystemAccount account)
    {
        _repo.UpdateAccount(account);
    }

    public void DeleteAccount(short id)
    {
        _repo.DeleteAccount(id);
    }

    public bool IsEmailExists(string email, short currentAccountId)
    {
        return _repo.IsEmailExists(email, currentAccountId);
    }

}