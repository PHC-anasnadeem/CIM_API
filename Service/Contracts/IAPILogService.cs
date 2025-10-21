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
public interface IAPILogService : IDisposable
{
 IEnumerable<APILog> GetAPILogs();
IQueryable<APILog> GetAPILogs(Expression<Func<APILog, bool>> where);
APILog GetAPILogById(int id);
void InsertAPILog(APILog objAPILog);
void InsertBulkAPILog(IEnumerable<APILog> objAPILog);
void UpdateAPILog(APILog objAPILog);
void DeleteAPILog(APILog objAPILog);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
