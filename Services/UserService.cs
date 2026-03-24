using D02K16_BlazorApp_test.Database;
using D02K16_BlazorApp_test.Model;
using Microsoft.JSInterop;
using MySql.Data.MySqlClient;
using System.Data;
namespace D02K16_BlazorApp_test.Services
{
	public class UserService
	{
		public async Task<List<User>> GetUsers()
		{
			var list = new List<User>();
			try
			{
				using var conn = MySQLDBUtils.GetMySqlConnection();
				await conn.OpenAsync();
				using var cmd = new MySqlCommand("SELECT id, name, age, email, password FROM users ORDER BY id", conn);
				using var reader = cmd.ExecuteReader();
				while (reader.Read())
				{
					list.Add(new User
					{
						Id = reader.GetInt32("id"),
						Name = reader.GetString("name"),
						Age = reader.GetInt32("age"),
						Email = reader.GetString("email"),
						Password = reader.GetString("password")
					});
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Lỗi lấy users: {ex.Message}");
			}
			return list;
		}

		public async Task<bool> DeleteUser(int id)
		{
			try
			{
				using var conn = MySQLDBUtils.GetMySqlConnection();
				await conn.OpenAsync();
				using var cmd = new MySqlCommand("DELETE FROM users WHERE id = @id", conn);
				cmd.Parameters.AddWithValue("@id", id);
				return await cmd.ExecuteNonQueryAsync() > 0;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Lỗi xóa user: {ex.Message}");
				return false;
			}
		}

		public async Task<bool> InsertUser(User user)
		{
			try
			{
				using var conn = MySQLDBUtils.GetMySqlConnection();
				await conn.OpenAsync();
				var sql = @"INSERT INTO users (name, age, email, password)
                        VALUES (@name, @age, @email, @password)";
				using var cmd = new MySqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@name", user.Name);
				cmd.Parameters.AddWithValue("@age", user.Age);
				cmd.Parameters.AddWithValue("@email", user.Email);
				cmd.Parameters.AddWithValue("@password", user.Password);
				await cmd.ExecuteNonQueryAsync();
				return true;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Lỗi thêm user: {ex.Message}");
				return false;
			}
		}

		// Lấy chi tiết 1 người dùng theo ID
		public async Task<User?> GetUserById(int id)
		{
			using var conn = MySQLDBUtils.GetMySqlConnection();
			await conn.OpenAsync();
			var sql = "SELECT id, name, age, email, password FROM users WHERE id = @id";
			using var cmd = new MySqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@id", id);

			using var reader = await cmd.ExecuteReaderAsync();
			if (await reader.ReadAsync())
			{
				return new User
				{
					Id = reader.GetInt32("id"),
					Name = reader.GetString("name"),
					Age = reader.GetInt32("age"),
					Email = reader.GetString("email"),
					Password = reader.GetString("password")
				};
			}
			return null;
		}

		// Cập nhật thông tin người dùng
		public async Task<bool> UpdateUser(User user, string newPassword)
		{
			try
			{
				using var conn = MySQLDBUtils.GetMySqlConnection();
				await conn.OpenAsync();

				string sql = string.IsNullOrWhiteSpace(newPassword)
					? "UPDATE users SET name = @name, age = @age, email = @email WHERE id = @id"
					: "UPDATE users SET name = @name, age = @age, email = @email, password = @password WHERE id = @id";

				using var cmd = new MySqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@name", user.Name);
				cmd.Parameters.AddWithValue("@age", user.Age);
				cmd.Parameters.AddWithValue("@email", user.Email);
				cmd.Parameters.AddWithValue("@id", user.Id);

				if (!string.IsNullOrWhiteSpace(newPassword))
					cmd.Parameters.AddWithValue("@password", newPassword);

				return await cmd.ExecuteNonQueryAsync() > 0;
			}
			catch (Exception ex)
			{
				Console.WriteLine($"Lỗi UpdateUser: {ex.Message}");
				return false;
			}
		}
	}
}
