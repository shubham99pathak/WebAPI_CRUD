using WebAPI_CRUD.DTOs;
using WebAPI_CRUD.Models;

namespace WebAPI_CRUD.Mappings
{
    public static class UserMapper
    {
        public static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                UserID = user.UserID,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                City = user.City,
                Country = user.Country,
                DateOfBirth = user.DateOfBirth,
                CreatedAt = user.CreatedAt,
                IsDeleted = user.IsDeleted,
            };
        }

        public static User MapToEntity(UserDto userDto)
        {
            return new User
            {
                UserID = userDto.UserID,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                City = userDto.City,
                Country = userDto.Country,
                DateOfBirth = userDto.DateOfBirth,
                CreatedAt = userDto.CreatedAt,
                IsDeleted = userDto.IsDeleted,
            };
        }
    }
}