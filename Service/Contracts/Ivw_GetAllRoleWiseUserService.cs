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
public interface Ivw_GetAllRoleWiseUserService : IDisposable
{
 IEnumerable<vw_GetAllRoleWiseUser> Getvw_GetAllRoleWiseUsers();
IQueryable<vw_GetAllRoleWiseUser> Getvw_GetAllRoleWiseUsers(Expression<Func<vw_GetAllRoleWiseUser, bool>> where);
vw_GetAllRoleWiseUser Getvw_GetAllRoleWiseUserById(int id);
void Insertvw_GetAllRoleWiseUser(vw_GetAllRoleWiseUser objvw_GetAllRoleWiseUser);
void InsertBulkvw_GetAllRoleWiseUser(IEnumerable<vw_GetAllRoleWiseUser> objvw_GetAllRoleWiseUser);
void Updatevw_GetAllRoleWiseUser(vw_GetAllRoleWiseUser objvw_GetAllRoleWiseUser);
void Deletevw_GetAllRoleWiseUser(vw_GetAllRoleWiseUser objvw_GetAllRoleWiseUser);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
