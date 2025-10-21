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
public interface ItblLegal_Travel_TransactionService : IDisposable
{
 IEnumerable<tblLegal_Travel_Transaction> GettblLegal_Travel_Transactions();
IQueryable<tblLegal_Travel_Transaction> GettblLegal_Travel_Transactions(Expression<Func<tblLegal_Travel_Transaction, bool>> where);
tblLegal_Travel_Transaction GettblLegal_Travel_TransactionById(int id);
void InserttblLegal_Travel_Transaction(tblLegal_Travel_Transaction objtblLegal_Travel_Transaction);
void InsertBulktblLegal_Travel_Transaction(IEnumerable<tblLegal_Travel_Transaction> objtblLegal_Travel_Transaction);
void UpdatetblLegal_Travel_Transaction(tblLegal_Travel_Transaction objtblLegal_Travel_Transaction);
void DeletetblLegal_Travel_Transaction(tblLegal_Travel_Transaction objtblLegal_Travel_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
