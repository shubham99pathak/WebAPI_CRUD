using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using WebAPI_CRUD.Data;
using WebAPI_CRUD.Models;

namespace WebAPI_CRUD.Repositories
{
    public class UserRepository
    {
        private readonly WebAPIDbContext _context;

        public UserRepository(WebAPIDbContext context)
        {
            _context = context;
        }

        public async Task InsertUserAsync(User user)
        {
            var parameters = new[]
            {
                new SqlParameter("@FirstName", user.FirstName),
                new SqlParameter("@LastName", user.LastName),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PhoneNumber", user.PhoneNumber),
                new SqlParameter("@City", user.City),
                new SqlParameter("@Country", user.Country),
                new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = user.DateOfBirth }
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_InsertUser @FirstName, @LastName, @Email, @PhoneNumber, @City, @Country, @DateOfBirth",
                parameters
            );
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.User
                .FromSqlRaw("EXEC sp_GetUser")
                .ToListAsync();
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            var param = new SqlParameter("@UserID", userId);

            return await _context.User
                .FromSqlRaw("EXEC sp_GetUser @UserID", param)
                .AsAsyncEnumerable()
                .FirstOrDefaultAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            var parameters = new[]
            {
                new SqlParameter("@UserID", user.UserID),
                new SqlParameter("@FirstName", user.FirstName),
                new SqlParameter("@LastName", user.LastName),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PhoneNumber", user.PhoneNumber),
                new SqlParameter("@City", user.City),
                new SqlParameter("@Country", user.Country),
                new SqlParameter("@DateOfBirth", SqlDbType.Date) { Value = user.DateOfBirth }
            };

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_UpdateUser @UserID, @FirstName, @LastName, @Email, @PhoneNumber, @City, @Country, @DateOfBirth",
                parameters
            );
        }

        public async Task DeleteUserAsync(int userId)
        {
            var param = new SqlParameter("@UserID", userId);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_DeleteUser @UserID",
                param
            );
        }

        public async Task ReactivateUserAsync(int userId)
        {
            var param = new SqlParameter("@UserID", userId);

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC sp_ReactiveUser @UserID",
                param
            );
        }
    }
}