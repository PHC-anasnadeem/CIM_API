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
public interface IActivityLogService : IDisposable
{
 IEnumerable<ActivityLog> GetActivityLogs();
IQueryable<ActivityLog> GetActivityLogs(Expression<Func<ActivityLog, bool>> where);
ActivityLog GetActivityLogById(int id);
void InsertActivityLog(ActivityLog objActivityLog);
void InsertBulkActivityLog(IEnumerable<ActivityLog> objActivityLog);
void UpdateActivityLog(ActivityLog objActivityLog);
void DeleteActivityLog(ActivityLog objActivityLog);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
