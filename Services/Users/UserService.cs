using InventoryDispatch.API.Interfaces.Users;
using InventoryDispatch.API.Models.Users;

namespace InventoryDispatch.API.Services.Users
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _userRepository.GetAllAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User> CreateAsync(User user)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            return await _userRepository.CreateAsync(user);
        }
        public async Task<User?> UpdateAsync(User user)
        {
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            return await _userRepository.UpdateAsync(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
        public async Task<User?> GetByEmployeeIdAsync(string employeeId)
        {
            return await _userRepository.GetByEmployeeIdAsync(employeeId);
        }
    }
}