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
public interface ItblReceived_TransactionService : IDisposable
{
 IEnumerable<tblReceived_Transaction> GettblReceived_Transactions();
IQueryable<tblReceived_Transaction> GettblReceived_Transactions(Expression<Func<tblReceived_Transaction, bool>> where);
tblReceived_Transaction GettblReceived_TransactionById(int id);
void InserttblReceived_Transaction(tblReceived_Transaction objtblReceived_Transaction);
void InsertBulktblReceived_Transaction(IEnumerable<tblReceived_Transaction> objtblReceived_Transaction);
void UpdatetblReceived_Transaction(tblReceived_Transaction objtblReceived_Transaction);
void DeletetblReceived_Transaction(tblReceived_Transaction objtblReceived_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
