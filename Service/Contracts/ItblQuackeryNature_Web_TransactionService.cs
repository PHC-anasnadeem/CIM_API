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
public interface ItblQuackeryNature_Web_TransactionService : IDisposable
{
 IEnumerable<tblQuackeryNature_Web_Transaction> GettblQuackeryNature_Web_Transactions();
IQueryable<tblQuackeryNature_Web_Transaction> GettblQuackeryNature_Web_Transactions(Expression<Func<tblQuackeryNature_Web_Transaction, bool>> where);
tblQuackeryNature_Web_Transaction GettblQuackeryNature_Web_TransactionById(int id);
void InserttblQuackeryNature_Web_Transaction(tblQuackeryNature_Web_Transaction objtblQuackeryNature_Web_Transaction);
void InsertBulktblQuackeryNature_Web_Transaction(IEnumerable<tblQuackeryNature_Web_Transaction> objtblQuackeryNature_Web_Transaction);
void UpdatetblQuackeryNature_Web_Transaction(tblQuackeryNature_Web_Transaction objtblQuackeryNature_Web_Transaction);
void DeletetblQuackeryNature_Web_Transaction(tblQuackeryNature_Web_Transaction objtblQuackeryNature_Web_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
