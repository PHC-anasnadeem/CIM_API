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
public interface ItblDespatched_TransactionService : IDisposable
{
 IEnumerable<tblDespatched_Transaction> GettblDespatched_Transactions();
IQueryable<tblDespatched_Transaction> GettblDespatched_Transactions(Expression<Func<tblDespatched_Transaction, bool>> where);
tblDespatched_Transaction GettblDespatched_TransactionById(int id);
void InserttblDespatched_Transaction(tblDespatched_Transaction objtblDespatched_Transaction);
void InsertBulktblDespatched_Transaction(IEnumerable<tblDespatched_Transaction> objtblDespatched_Transaction);
void UpdatetblDespatched_Transaction(tblDespatched_Transaction objtblDespatched_Transaction);
void DeletetblDespatched_Transaction(tblDespatched_Transaction objtblDespatched_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
