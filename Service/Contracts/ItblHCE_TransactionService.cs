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
public interface ItblHCE_TransactionService : IDisposable
{
 IEnumerable<tblHCE_Transaction> GettblHCE_Transactions();
IQueryable<tblHCE_Transaction> GettblHCE_Transactions(Expression<Func<tblHCE_Transaction, bool>> where);
tblHCE_Transaction GettblHCE_TransactionById(int id);
void InserttblHCE_Transaction(tblHCE_Transaction objtblHCE_Transaction);
void InsertBulktblHCE_Transaction(IEnumerable<tblHCE_Transaction> objtblHCE_Transaction);
void UpdatetblHCE_Transaction(tblHCE_Transaction objtblHCE_Transaction);
void DeletetblHCE_Transaction(tblHCE_Transaction objtblHCE_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
