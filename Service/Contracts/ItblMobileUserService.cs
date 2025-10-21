using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;

using System.Data;
using System.Linq.Expressions;
using System.Linq;
using Microsoft.Data.SqlClient;
namespace Service.Contracts
{
public interface ItblMobileUserService : IDisposable
{
 IEnumerable<tblMobileUser> GettblMobileUsers();
IQueryable<tblMobileUser> GettblMobileUsers(Expression<Func<tblMobileUser, bool>> where);
tblMobileUser GettblMobileUserById(int id);
void InserttblMobileUser(tblMobileUser objtblMobileUser);
void InsertBulktblMobileUser(IEnumerable<tblMobileUser> objtblMobileUser);
void UpdatetblMobileUser(tblMobileUser objtblMobileUser);
void DeletetblMobileUser(tblMobileUser objtblMobileUser);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
