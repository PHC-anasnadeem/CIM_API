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
public interface Ivw_TestMobileUserService : IDisposable
{
 IEnumerable<vw_TestMobileUser> Getvw_TestMobileUsers();
IQueryable<vw_TestMobileUser> Getvw_TestMobileUsers(Expression<Func<vw_TestMobileUser, bool>> where);
vw_TestMobileUser Getvw_TestMobileUserById(int id);
void Insertvw_TestMobileUser(vw_TestMobileUser objvw_TestMobileUser);
void InsertBulkvw_TestMobileUser(IEnumerable<vw_TestMobileUser> objvw_TestMobileUser);
void Updatevw_TestMobileUser(vw_TestMobileUser objvw_TestMobileUser);
void Deletevw_TestMobileUser(vw_TestMobileUser objvw_TestMobileUser);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
