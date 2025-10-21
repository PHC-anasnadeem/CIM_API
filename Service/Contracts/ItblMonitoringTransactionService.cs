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
public interface ItblMonitoringTransactionService : IDisposable
{
 IEnumerable<tblMonitoringTransaction> GettblMonitoringTransactions();
IQueryable<tblMonitoringTransaction> GettblMonitoringTransactions(Expression<Func<tblMonitoringTransaction, bool>> where);
tblMonitoringTransaction GettblMonitoringTransactionById(int id);
void InserttblMonitoringTransaction(tblMonitoringTransaction objtblMonitoringTransaction);
void InsertBulktblMonitoringTransaction(IEnumerable<tblMonitoringTransaction> objtblMonitoringTransaction);
void UpdatetblMonitoringTransaction(tblMonitoringTransaction objtblMonitoringTransaction);
void DeletetblMonitoringTransaction(tblMonitoringTransaction objtblMonitoringTransaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
