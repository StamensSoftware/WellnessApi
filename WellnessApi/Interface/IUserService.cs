using WellnessApi.Models;
using TaskManagementSystem.Service.Utility;
using WellnessApi.Models;
using WellnessApi.Dtos;
using Microsoft.AspNetCore.Identity;

namespace WellnessApi.Interface
{
    public interface IUserService
    {
        Task<ApiResponse<IdentityResult>> Register(Registration registration);

        Task<ApiResponse<LoginResponse>> Login(LoginRequest login);

        Task<User> FindByNameAsync(string username);

        Task<ApiResponse<dynamic>> GetAllUsers();
    }
}
