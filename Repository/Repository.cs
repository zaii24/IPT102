using Dapper;
using Microsoft.Data.SqlClient;
using Repository.Interface;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
	public class Repository<Student> : IRepository<Student>
	  where Student : class
	{
		private static SqlConnection CreateConnection(string connectionString)
			=> new SqlConnection(connectionString);

		public async Task<IEnumerable<Student>> GetAllAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null)
		{
			using var connection = CreateConnection(connectionString);

			return await connection.QueryAsync<Student>(
				storedProcedure,
				parameters,
				commandType: CommandType.StoredProcedure
			);
		}

		public async Task<Student> GetSingleAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null)
		{
			using var connection = CreateConnection(connectionString);

			return await connection.QueryFirstOrDefault(
				storedProcedure,
				parameters,
				commandType: CommandType.StoredProcedure
			);
		}

		public async Task<bool> AddAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null)
		{
			using var connection = CreateConnection(connectionString);

			int rows = await connection.ExecuteAsync(
				storedProcedure,
				parameters,
				commandType: CommandType.StoredProcedure
			);

			return rows > 0;
		}

		public async Task<bool> UpdateAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null)
		{
			using var connection = CreateConnection(connectionString);

			int rows = await connection.ExecuteAsync(
				storedProcedure,
				parameters,
				commandType: CommandType.StoredProcedure
			);

			return rows > 0;
		}

		public async Task<bool> DeleteAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null)
		{
			using var connection = CreateConnection(connectionString);

			int rows = await connection.ExecuteAsync(
				storedProcedure,
				parameters,
				commandType: CommandType.StoredProcedure
			);

			return rows > 0;
		}
	}
}
