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
public interface ItblComplaintTransactionService : IDisposable
{
 IEnumerable<tblComplaintTransaction> GettblComplaintTransactions();
IQueryable<tblComplaintTransaction> GettblComplaintTransactions(Expression<Func<tblComplaintTransaction, bool>> where);
tblComplaintTransaction GettblComplaintTransactionById(int id);
void InserttblComplaintTransaction(tblComplaintTransaction objtblComplaintTransaction);
void InsertBulktblComplaintTransaction(IEnumerable<tblComplaintTransaction> objtblComplaintTransaction);
void UpdatetblComplaintTransaction(tblComplaintTransaction objtblComplaintTransaction);
void DeletetblComplaintTransaction(tblComplaintTransaction objtblComplaintTransaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
