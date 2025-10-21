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
public interface ITransactionLogService : IDisposable
{
 IEnumerable<TransactionLog> GetTransactionLogs();
IQueryable<TransactionLog> GetTransactionLogs(Expression<Func<TransactionLog, bool>> where);
TransactionLog GetTransactionLogById(int id);
void InsertTransactionLog(TransactionLog objTransactionLog);
void InsertBulkTransactionLog(IEnumerable<TransactionLog> objTransactionLog);
void UpdateTransactionLog(TransactionLog objTransactionLog);
void DeleteTransactionLog(TransactionLog objTransactionLog);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
