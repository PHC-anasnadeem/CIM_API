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
public interface Ivw_GetAllActionWithUserService : IDisposable
{
 IEnumerable<vw_GetAllActionWithUser> Getvw_GetAllActionWithUsers();
IQueryable<vw_GetAllActionWithUser> Getvw_GetAllActionWithUsers(Expression<Func<vw_GetAllActionWithUser, bool>> where);
vw_GetAllActionWithUser Getvw_GetAllActionWithUserById(int id);
void Insertvw_GetAllActionWithUser(vw_GetAllActionWithUser objvw_GetAllActionWithUser);
void InsertBulkvw_GetAllActionWithUser(IEnumerable<vw_GetAllActionWithUser> objvw_GetAllActionWithUser);
void Updatevw_GetAllActionWithUser(vw_GetAllActionWithUser objvw_GetAllActionWithUser);
void Deletevw_GetAllActionWithUser(vw_GetAllActionWithUser objvw_GetAllActionWithUser);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
