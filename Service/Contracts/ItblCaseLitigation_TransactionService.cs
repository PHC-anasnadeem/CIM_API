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
public interface ItblCaseLitigation_TransactionService : IDisposable
{
 IEnumerable<tblCaseLitigation_Transaction> GettblCaseLitigation_Transactions();
IQueryable<tblCaseLitigation_Transaction> GettblCaseLitigation_Transactions(Expression<Func<tblCaseLitigation_Transaction, bool>> where);
tblCaseLitigation_Transaction GettblCaseLitigation_TransactionById(int id);
void InserttblCaseLitigation_Transaction(tblCaseLitigation_Transaction objtblCaseLitigation_Transaction);
void InsertBulktblCaseLitigation_Transaction(IEnumerable<tblCaseLitigation_Transaction> objtblCaseLitigation_Transaction);
void UpdatetblCaseLitigation_Transaction(tblCaseLitigation_Transaction objtblCaseLitigation_Transaction);
void DeletetblCaseLitigation_Transaction(tblCaseLitigation_Transaction objtblCaseLitigation_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
