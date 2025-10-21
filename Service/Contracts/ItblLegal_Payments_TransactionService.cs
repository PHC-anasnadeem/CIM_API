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
public interface ItblLegal_Payments_TransactionService : IDisposable
{
 IEnumerable<tblLegal_Payments_Transaction> GettblLegal_Payments_Transactions();
IQueryable<tblLegal_Payments_Transaction> GettblLegal_Payments_Transactions(Expression<Func<tblLegal_Payments_Transaction, bool>> where);
tblLegal_Payments_Transaction GettblLegal_Payments_TransactionById(int id);
void InserttblLegal_Payments_Transaction(tblLegal_Payments_Transaction objtblLegal_Payments_Transaction);
void InsertBulktblLegal_Payments_Transaction(IEnumerable<tblLegal_Payments_Transaction> objtblLegal_Payments_Transaction);
void UpdatetblLegal_Payments_Transaction(tblLegal_Payments_Transaction objtblLegal_Payments_Transaction);
void DeletetblLegal_Payments_Transaction(tblLegal_Payments_Transaction objtblLegal_Payments_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
