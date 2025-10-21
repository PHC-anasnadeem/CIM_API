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
public interface ItblMobileUsers_LogService : IDisposable
{
 IEnumerable<tblMobileUsers_Log> GettblMobileUsers_Logs();
IQueryable<tblMobileUsers_Log> GettblMobileUsers_Logs(Expression<Func<tblMobileUsers_Log, bool>> where);
tblMobileUsers_Log GettblMobileUsers_LogById(int id);
void InserttblMobileUsers_Log(tblMobileUsers_Log objtblMobileUsers_Log);
void InsertBulktblMobileUsers_Log(IEnumerable<tblMobileUsers_Log> objtblMobileUsers_Log);
void UpdatetblMobileUsers_Log(tblMobileUsers_Log objtblMobileUsers_Log);
void DeletetblMobileUsers_Log(tblMobileUsers_Log objtblMobileUsers_Log);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
