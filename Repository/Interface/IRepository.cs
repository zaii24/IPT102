using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Headers;
using Dapper;


namespace Repository.Interface
{
	public interface IRepository<Student>
		where Student : class
	{
		Task<IEnumerable<Student>> GetAllAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null
		);

		Task<Student?> GetSingleAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null
		);

		Task<bool> AddAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null
		);

		Task<bool> UpdateAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null
		);

		Task<bool> DeleteAsync(
			string connectionString,
			string storedProcedure,
			DynamicParameters parameters = null
		);
	}
}
