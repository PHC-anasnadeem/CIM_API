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
public interface ItblQuackSealed_Web_TransactionService : IDisposable
{
 IEnumerable<tblQuackSealed_Web_Transaction> GettblQuackSealed_Web_Transactions();
IQueryable<tblQuackSealed_Web_Transaction> GettblQuackSealed_Web_Transactions(Expression<Func<tblQuackSealed_Web_Transaction, bool>> where);
tblQuackSealed_Web_Transaction GettblQuackSealed_Web_TransactionById(int id);
void InserttblQuackSealed_Web_Transaction(tblQuackSealed_Web_Transaction objtblQuackSealed_Web_Transaction);
void InsertBulktblQuackSealed_Web_Transaction(IEnumerable<tblQuackSealed_Web_Transaction> objtblQuackSealed_Web_Transaction);
void UpdatetblQuackSealed_Web_Transaction(tblQuackSealed_Web_Transaction objtblQuackSealed_Web_Transaction);
void DeletetblQuackSealed_Web_Transaction(tblQuackSealed_Web_Transaction objtblQuackSealed_Web_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
