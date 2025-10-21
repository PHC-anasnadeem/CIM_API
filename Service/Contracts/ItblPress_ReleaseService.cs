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
public interface ItblPress_ReleaseService : IDisposable
{
 IEnumerable<tblPress_Release> GettblPress_Releases();
IQueryable<tblPress_Release> GettblPress_Releases(Expression<Func<tblPress_Release, bool>> where);
tblPress_Release GettblPress_ReleaseById(int id);
void InserttblPress_Release(tblPress_Release objtblPress_Release);
void InsertBulktblPress_Release(IEnumerable<tblPress_Release> objtblPress_Release);
void UpdatetblPress_Release(tblPress_Release objtblPress_Release);
void DeletetblPress_Release(tblPress_Release objtblPress_Release);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
