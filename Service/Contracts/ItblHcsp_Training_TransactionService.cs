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
public interface ItblHcsp_Training_TransactionService : IDisposable
{
 IEnumerable<tblHcsp_Training_Transaction> GettblHcsp_Training_Transactions();
IQueryable<tblHcsp_Training_Transaction> GettblHcsp_Training_Transactions(Expression<Func<tblHcsp_Training_Transaction, bool>> where);
tblHcsp_Training_Transaction GettblHcsp_Training_TransactionById(int id);
void InserttblHcsp_Training_Transaction(tblHcsp_Training_Transaction objtblHcsp_Training_Transaction);
void InsertBulktblHcsp_Training_Transaction(IEnumerable<tblHcsp_Training_Transaction> objtblHcsp_Training_Transaction);
void UpdatetblHcsp_Training_Transaction(tblHcsp_Training_Transaction objtblHcsp_Training_Transaction);
void DeletetblHcsp_Training_Transaction(tblHcsp_Training_Transaction objtblHcsp_Training_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
