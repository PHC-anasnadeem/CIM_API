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
public interface ItblFileEnteredStatus_TransactionService : IDisposable
{
 IEnumerable<tblFileEnteredStatus_Transaction> GettblFileEnteredStatus_Transactions();
IQueryable<tblFileEnteredStatus_Transaction> GettblFileEnteredStatus_Transactions(Expression<Func<tblFileEnteredStatus_Transaction, bool>> where);
tblFileEnteredStatus_Transaction GettblFileEnteredStatus_TransactionById(int id);
void InserttblFileEnteredStatus_Transaction(tblFileEnteredStatus_Transaction objtblFileEnteredStatus_Transaction);
void InsertBulktblFileEnteredStatus_Transaction(IEnumerable<tblFileEnteredStatus_Transaction> objtblFileEnteredStatus_Transaction);
void UpdatetblFileEnteredStatus_Transaction(tblFileEnteredStatus_Transaction objtblFileEnteredStatus_Transaction);
void DeletetblFileEnteredStatus_Transaction(tblFileEnteredStatus_Transaction objtblFileEnteredStatus_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
