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
public interface ItblHceLoginService : IDisposable
{
 IEnumerable<tblHceLogin> GettblHceLogins();
IQueryable<tblHceLogin> GettblHceLogins(Expression<Func<tblHceLogin, bool>> where);
tblHceLogin GettblHceLoginById(int id);
void InserttblHceLogin(tblHceLogin objtblHceLogin);
void InsertBulktblHceLogin(IEnumerable<tblHceLogin> objtblHceLogin);
void UpdatetblHceLogin(tblHceLogin objtblHceLogin);
void DeletetblHceLogin(tblHceLogin objtblHceLogin);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
