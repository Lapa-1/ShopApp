using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Models;
using ShopApp.Core.DTOs;
using Dapper;
using Npgsql;
using System.Data;

namespace ShopApp.Services
{
    public class UserService
    {
        private readonly IUserRepository _userRepo;
        private readonly string _connectionString;

        public UserService(IUserRepository userRepo, string connectionString)
        {
            _userRepo = userRepo;
            _connectionString = connectionString;
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new Exception("Логин и пароль обязательны.");

            var user = await _userRepo.AuthenticateAsync(email, password);
            if (user == null)
                throw new Exception("Неверный логин или пароль.");

            if (!user.IsActive)
                throw new Exception("Ваш аккаунт заблокирован. Обратитесь к администратору.");

            await _userRepo.UpdateLastVisitAsync(user.UserId);

            return user;
        }


        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("p_email", dto.Email);
            parameters.Add("p_password", dto.Password);
            parameters.Add("p_fio", dto.Fio);
            parameters.Add("p_phone", dto.Phone);
            parameters.Add("p_birth_date", dto.BirthDate);
            parameters.Add("result_message", dbType: DbType.String, direction: ParameterDirection.InputOutput, size: 255);

            await conn.ExecuteAsync(
                "CALL RegisterUser(@p_email, @p_password, @p_fio, @p_phone, @p_birth_date, @result_message)",
                parameters);

            var result = parameters.Get<string>("result_message");

            // Логирование регистрации
            if (result.Contains("успешна", StringComparison.OrdinalIgnoreCase))
            {
                var user = await GetUserByEmailAsync(dto.Email);
                if (user != null)
                {
                    await AddLogAsync(user.UserId, "Регистрация",
                        $"Пользователь {dto.Fio} ({dto.Email}) зарегистрировался в системе");
                }
            }

            return result;
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepo.GetUserByEmailAsync(email);
        }
        public async Task AddLogAsync(int? userId, string action, string details)
        {
            using var conn = new Npgsql.NpgsqlConnection(_connectionString);
            var sql = @"
        INSERT INTO logs (user_id, action, details, timestamp)
        VALUES (@UserId, @Action, @Details, @Timestamp)";

            await conn.ExecuteAsync(sql, new
            {
                UserId = userId,
                Action = action,
                Details = details,
                Timestamp = DateTime.Now
            });
        }
        public async Task<IEnumerable<User>> GetAllUsersAsync() => await _userRepo.GetAllUsersAsync();
        public async Task<IEnumerable<Role>> GetAllRolesAsync() => await _userRepo.GetAllRolesAsync();
        public async Task AddRoleToUserAsync(int userId, int roleId) => await _userRepo.AddRoleToUserAsync(userId, roleId);
        public async Task RemoveRoleFromUserAsync(int userId, int roleId) => await _userRepo.RemoveRoleFromUserAsync(userId, roleId);
        public async Task UpdateUserAsync(User user) => await _userRepo.UpdateUserAsync(user);
        public async Task DeleteUserAsync(int userId) => await _userRepo.DeleteUserAsync(userId);
        public async Task<IEnumerable<User>> GetClientsAsync()
    => await _userRepo.GetClientsAsync();
    }
}
