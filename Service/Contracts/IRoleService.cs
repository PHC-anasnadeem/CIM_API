using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface IRoleService : IDisposable
{
 IEnumerable<Role> GetRoles();
IQueryable<Role> GetRoles(Expression<Func<Role, bool>> where);
Role GetRoleById(int id);
void InsertRole(Role objRole);
void InsertBulkRole(IEnumerable<Role> objRole);
void UpdateRole(Role objRole);
void DeleteRole(Role objRole);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
