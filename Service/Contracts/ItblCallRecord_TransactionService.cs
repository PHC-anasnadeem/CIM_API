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
public interface ItblCallRecord_TransactionService : IDisposable
{
 IEnumerable<tblCallRecord_Transaction> GettblCallRecord_Transactions();
IQueryable<tblCallRecord_Transaction> GettblCallRecord_Transactions(Expression<Func<tblCallRecord_Transaction, bool>> where);
tblCallRecord_Transaction GettblCallRecord_TransactionById(int id);
void InserttblCallRecord_Transaction(tblCallRecord_Transaction objtblCallRecord_Transaction);
void InsertBulktblCallRecord_Transaction(IEnumerable<tblCallRecord_Transaction> objtblCallRecord_Transaction);
void UpdatetblCallRecord_Transaction(tblCallRecord_Transaction objtblCallRecord_Transaction);
void DeletetblCallRecord_Transaction(tblCallRecord_Transaction objtblCallRecord_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
