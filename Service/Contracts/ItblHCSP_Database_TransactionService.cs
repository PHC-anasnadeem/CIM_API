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
public interface ItblHCSP_Database_TransactionService : IDisposable
{
 IEnumerable<tblHCSP_Database_Transaction> GettblHCSP_Database_Transactions();
IQueryable<tblHCSP_Database_Transaction> GettblHCSP_Database_Transactions(Expression<Func<tblHCSP_Database_Transaction, bool>> where);
tblHCSP_Database_Transaction GettblHCSP_Database_TransactionById(int id);
void InserttblHCSP_Database_Transaction(tblHCSP_Database_Transaction objtblHCSP_Database_Transaction);
void InsertBulktblHCSP_Database_Transaction(IEnumerable<tblHCSP_Database_Transaction> objtblHCSP_Database_Transaction);
void UpdatetblHCSP_Database_Transaction(tblHCSP_Database_Transaction objtblHCSP_Database_Transaction);
void DeletetblHCSP_Database_Transaction(tblHCSP_Database_Transaction objtblHCSP_Database_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
