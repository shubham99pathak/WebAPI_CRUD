using Microsoft.AspNetCore.Mvc;
using WebAPI_CRUD.DTOs;
using WebAPI_CRUD.Mappings;
using WebAPI_CRUD.Models;
using WebAPI_CRUD.Repositories;

namespace WebAPI_CRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]    
    public class UserController : ControllerBase
    {
        private readonly UserRepository _userRepository;

        public UserController(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpPost("CreateUser")]
        public async Task<IActionResult> CreateUser(UserDto userDto)
        {
            var newUser = new User()
            {
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                City = userDto.City,
                Country = userDto.Country,
                DateOfBirth = userDto.DateOfBirth
            };

            await _userRepository.InsertUserAsync(newUser);

            return Ok(new
            {
                Message = "User created successfully."
            });
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userRepository.GetAllUsersAsync();

            var result = users
                .Select(UserMapper.MapToDto)
                .ToList();

            return Ok(result);
        }

        [HttpGet("GetUserById/{userId}")]
        public async Task<IActionResult> GetUserById(int userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound();

            return Ok(UserMapper.MapToDto(user));
        }

        [HttpPut("UpdateUser/{userId}")]
        public async Task<IActionResult> UpdateUser(int userId, UserDto userDto)
        {
            var existingUser = await _userRepository.GetUserByIdAsync(userId);

            if (existingUser == null)
                return NotFound();

            existingUser = new Models.User()
            {
                UserID = existingUser.UserID,
                FirstName = !string.IsNullOrEmpty(userDto.FirstName) ? userDto.FirstName : existingUser.FirstName,
                LastName = !string.IsNullOrEmpty(userDto.LastName) ? userDto.LastName : existingUser.LastName,
                Email = !string.IsNullOrEmpty(userDto.Email) ? userDto.Email : existingUser.Email,
                PhoneNumber = !string.IsNullOrEmpty(userDto.PhoneNumber) ? userDto.PhoneNumber : existingUser.PhoneNumber,
                City = !string.IsNullOrEmpty(userDto.City) ? userDto.City : existingUser.City,
                Country = !string.IsNullOrEmpty(userDto.Country) ? userDto.Country : existingUser.Country,
                DateOfBirth = userDto.DateOfBirth != default(DateTime) ? userDto.DateOfBirth : existingUser.DateOfBirth,
                CreatedAt = existingUser.CreatedAt,
                IsDeleted = existingUser.IsDeleted
            };

            await _userRepository.UpdateUserAsync(existingUser);

            return Ok(new
            {
                Message = "User updated successfully."
            });
        }

        [HttpDelete("DeleteUser/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            await _userRepository.DeleteUserAsync(userId);

            return Ok(new
            {
                Message = "User deleted successfully."
            });
        }

        [HttpPatch("ReactivateUser/{userId}")]
        public async Task<IActionResult> ReactivateUser(int userId)
        {
            await _userRepository.ReactivateUserAsync(userId);

            return Ok(new
            {
                Message = "User reactivated successfully."
            });
        }
    }
}