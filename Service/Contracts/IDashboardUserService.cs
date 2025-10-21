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
public interface IDashboardUserService : IDisposable
{
 IEnumerable<DashboardUser> GetDashboardUsers();
IQueryable<DashboardUser> GetDashboardUsers(Expression<Func<DashboardUser, bool>> where);
DashboardUser GetDashboardUserById(int id);
void InsertDashboardUser(DashboardUser objDashboardUser);
void InsertBulkDashboardUser(IEnumerable<DashboardUser> objDashboardUser);
void UpdateDashboardUser(DashboardUser objDashboardUser);
void DeleteDashboardUser(DashboardUser objDashboardUser);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
