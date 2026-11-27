using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using ShopApp.Core.Interfaces;
using ShopApp.Core.Models;

namespace ShopApp.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private DateTime? ConvertToDate(object? value)
        {
            if (value == null || value == DBNull.Value)
                return null;

            if (value is DateOnly dateOnly)
                return dateOnly.ToDateTime(TimeOnly.MinValue);

            if (value is DateTime dateTime)
                return dateTime;

            return Convert.ToDateTime(value);
        }
        public async Task<IEnumerable<User>> GetClientsAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
        SELECT 
            u.user_id AS UserId,
            u.email AS Email,
            u.fio AS Fio,
            u.phone AS Phone,
            u.birth_date AS BirthDate,
            u.is_active AS IsActive,
            u.created_at AS CreatedAt,
            u.last_visit AS LastVisit,
            u.total_purchases AS TotalPurchases,
            u.additional_info AS AdditionalInfo
        FROM users u
        INNER JOIN user_roles ur ON u.user_id = ur.user_id
        INNER JOIN roles r ON ur.role_id = r.role_id
        WHERE r.role_name = 'client'
        ORDER BY u.fio";

            var rows = await conn.QueryAsync(sql);
            var users = new List<User>();

            foreach (var row in rows)
            {
                var user = new User
                {
                    UserId = Convert.ToInt32(row.userid),
                    Email = row.email?.ToString() ?? string.Empty,
                    Fio = row.fio?.ToString() ?? string.Empty,
                    Phone = row.phone?.ToString() ?? string.Empty,
                    BirthDate = ConvertToDate(row.birthdate),
                    IsActive = row.isactive != null ? Convert.ToBoolean(row.isactive) : true,
                    CreatedAt = ConvertToDate(row.createdat) ?? DateTime.Now,
                    LastVisit = ConvertToDate(row.lastvisit),
                    TotalPurchases = row.totalpurchases != null ? Convert.ToDecimal(row.totalpurchases) : 0,
                    AdditionalInfo = row.additionalinfo?.ToString(),
                    Roles = new List<string> { "client" }
                };

                users.Add(user);
            }

            return users;
        }
        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = "SELECT * FROM AuthorizeUser(@email, @password)";
            var result = await conn.QueryAsync<dynamic>(sql, new { email, password });
            var row = result.FirstOrDefault();
            if (row == null) return null;

            return new User
            {
                UserId = row.user_id,
                Email = row.email,
                Fio = row.fio,
                IsActive = row.is_active,
                Roles = new List<string> { row.role_name }
            };
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    user_id AS UserId,
                    email AS Email,
                    fio AS Fio,
                    phone AS Phone,
                    birth_date AS BirthDate,
                    is_active AS IsActive,
                    created_at AS CreatedAt,
                    last_visit AS LastVisit,
                    total_purchases AS TotalPurchases,
                    additional_info AS AdditionalInfo
                FROM users WHERE email = @email";

            var row = await conn.QueryFirstOrDefaultAsync(sql, new { email });
            if (row == null) return null;

            var user = new User
            {
                UserId = Convert.ToInt32(row.userid),
                Email = row.email?.ToString() ?? string.Empty,
                Fio = row.fio?.ToString() ?? string.Empty,
                Phone = row.phone?.ToString() ?? string.Empty,
                BirthDate = ConvertToDate(row.birthdate),
                IsActive = row.isactive != null ? Convert.ToBoolean(row.isactive) : true,
                CreatedAt = ConvertToDate(row.createdat) ?? DateTime.Now,
                LastVisit = ConvertToDate(row.lastvisit),
                TotalPurchases = row.totalpurchases != null ? Convert.ToDecimal(row.totalpurchases) : 0,
                AdditionalInfo = row.additionalinfo?.ToString(),
                Roles = new List<string>()
            };

            var rolesSql = @"
                SELECT r.role_name FROM user_roles ur 
                JOIN roles r ON ur.role_id = r.role_id 
                WHERE ur.user_id = @userId";
            user.Roles = (await conn.QueryAsync<string>(rolesSql, new { userId = user.UserId })).ToList();

            return user;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                SELECT 
                    user_id AS UserId,
                    email AS Email,
                    fio AS Fio,
                    phone AS Phone,
                    birth_date AS BirthDate,
                    is_active AS IsActive,
                    created_at AS CreatedAt,
                    last_visit AS LastVisit,
                    total_purchases AS TotalPurchases,
                    additional_info AS AdditionalInfo
                FROM users";

            var rows = await conn.QueryAsync(sql);
            var users = new List<User>();

            foreach (var row in rows)
            {
                var user = new User
                {
                    UserId = Convert.ToInt32(row.userid),
                    Email = row.email?.ToString() ?? string.Empty,
                    Fio = row.fio?.ToString() ?? string.Empty,
                    Phone = row.phone?.ToString() ?? string.Empty,
                    BirthDate = ConvertToDate(row.birthdate),
                    IsActive = row.isactive != null ? Convert.ToBoolean(row.isactive) : true,
                    CreatedAt = ConvertToDate(row.createdat) ?? DateTime.Now,
                    LastVisit = ConvertToDate(row.lastvisit),
                    TotalPurchases = row.totalpurchases != null ? Convert.ToDecimal(row.totalpurchases) : 0,
                    AdditionalInfo = row.additionalinfo?.ToString(),
                    Roles = new List<string>()
                };

                var rolesSql = @"
                    SELECT r.role_name FROM user_roles ur 
                    JOIN roles r ON ur.role_id = r.role_id 
                    WHERE ur.user_id = @userId";
                user.Roles = (await conn.QueryAsync<string>(rolesSql, new { userId = user.UserId })).ToList();

                users.Add(user);
            }

            return users;
        }

        public async Task<int> CreateUserAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                INSERT INTO users (email, fio, phone, birth_date, password_hash, is_active, created_at)
                VALUES (@Email, @Fio, @Phone, @BirthDate, @PasswordHash, @IsActive, @CreatedAt)
                RETURNING user_id";
            return await conn.ExecuteScalarAsync<int>(sql, user);
        }

        public async Task UpdateLastVisitAsync(int userId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("UPDATE users SET last_visit = CURRENT_DATE WHERE user_id = @userId", new { userId });
        }

        public async Task UpdateUserAsync(User user)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            var sql = @"
                UPDATE users 
                SET 
                    email = @Email,
                    fio = @Fio,
                    phone = @Phone,
                    birth_date = @BirthDate,
                    is_active = @IsActive,
                    additional_info = @AdditionalInfo,
                    total_purchases = @TotalPurchases,
                    last_visit = @LastVisit
                WHERE user_id = @UserId";
            await conn.ExecuteAsync(sql, user);
        }

        public async Task DeleteUserAsync(int userId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("DELETE FROM users WHERE user_id = @userId", new { userId });
        }

        public async Task AddRoleToUserAsync(int userId, int roleId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("INSERT INTO user_roles (user_id, role_id) VALUES (@userId, @roleId)", new { userId, roleId });
        }

        public async Task RemoveRoleFromUserAsync(int userId, int roleId)
        {
            using var conn = new NpgsqlConnection(_connectionString);
            await conn.ExecuteAsync("DELETE FROM user_roles WHERE user_id = @userId AND role_id = @roleId", new { userId, roleId });
        }

        public async Task<IEnumerable<Role>> GetAllRolesAsync()
        {
            using var conn = new NpgsqlConnection(_connectionString);
            return await conn.QueryAsync<Role>("SELECT role_id AS RoleId, role_name AS RoleName FROM roles");
        }
    }
}