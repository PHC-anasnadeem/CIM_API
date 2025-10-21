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
public interface ItblTender_TransactionService : IDisposable
{
 IEnumerable<tblTender_Transaction> GettblTender_Transactions();
IQueryable<tblTender_Transaction> GettblTender_Transactions(Expression<Func<tblTender_Transaction, bool>> where);
tblTender_Transaction GettblTender_TransactionById(int id);
void InserttblTender_Transaction(tblTender_Transaction objtblTender_Transaction);
void InsertBulktblTender_Transaction(IEnumerable<tblTender_Transaction> objtblTender_Transaction);
void UpdatetblTender_Transaction(tblTender_Transaction objtblTender_Transaction);
void DeletetblTender_Transaction(tblTender_Transaction objtblTender_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
