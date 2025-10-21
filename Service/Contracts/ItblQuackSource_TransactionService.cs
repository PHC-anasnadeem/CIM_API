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
public interface ItblQuackSource_TransactionService : IDisposable
{
 IEnumerable<tblQuackSource_Transaction> GettblQuackSource_Transactions();
IQueryable<tblQuackSource_Transaction> GettblQuackSource_Transactions(Expression<Func<tblQuackSource_Transaction, bool>> where);
tblQuackSource_Transaction GettblQuackSource_TransactionById(int id);
void InserttblQuackSource_Transaction(tblQuackSource_Transaction objtblQuackSource_Transaction);
void InsertBulktblQuackSource_Transaction(IEnumerable<tblQuackSource_Transaction> objtblQuackSource_Transaction);
void UpdatetblQuackSource_Transaction(tblQuackSource_Transaction objtblQuackSource_Transaction);
void DeletetblQuackSource_Transaction(tblQuackSource_Transaction objtblQuackSource_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
