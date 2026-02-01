using AssetManagement_FrontEnd.Models;
namespace AssetManagement_FrontEnd.Services.Account;

public interface IAccountService
{
    Task<User> CreateUser(User user);
    Task<User> UpdateUserById(string id,User user);
    Task<AccountResponse> GetAccountAsync(int pageIndex, int pageSize, string search);
    Task<List<SelectDepartmemt.Department>> GetActiveDepartmentsAsync();
    Task<bool> LockStatus(string id);
    Task<bool> UpdateUserStatus(User use, int newStatus);
    Task<User> GetDetailUserById(string id);
    Task<User> GetPersonalProfileAsync();
    Task<bool> ChangePasswordAsync(ChangePasswordRequest request);
}
