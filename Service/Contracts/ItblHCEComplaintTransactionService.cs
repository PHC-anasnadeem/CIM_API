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
public interface ItblHCEComplaintTransactionService : IDisposable
{
 IEnumerable<tblHCEComplaintTransaction> GettblHCEComplaintTransactions();
IQueryable<tblHCEComplaintTransaction> GettblHCEComplaintTransactions(Expression<Func<tblHCEComplaintTransaction, bool>> where);
tblHCEComplaintTransaction GettblHCEComplaintTransactionById(int id);
void InserttblHCEComplaintTransaction(tblHCEComplaintTransaction objtblHCEComplaintTransaction);
void InsertBulktblHCEComplaintTransaction(IEnumerable<tblHCEComplaintTransaction> objtblHCEComplaintTransaction);
void UpdatetblHCEComplaintTransaction(tblHCEComplaintTransaction objtblHCEComplaintTransaction);
void DeletetblHCEComplaintTransaction(tblHCEComplaintTransaction objtblHCEComplaintTransaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
