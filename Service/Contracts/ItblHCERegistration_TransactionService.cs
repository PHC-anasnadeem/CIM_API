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
public interface ItblHCERegistration_TransactionService : IDisposable
{
 IEnumerable<tblHCERegistration_Transaction> GettblHCERegistration_Transactions();
IQueryable<tblHCERegistration_Transaction> GettblHCERegistration_Transactions(Expression<Func<tblHCERegistration_Transaction, bool>> where);
tblHCERegistration_Transaction GettblHCERegistration_TransactionById(int id);
void InserttblHCERegistration_Transaction(tblHCERegistration_Transaction objtblHCERegistration_Transaction);
void InsertBulktblHCERegistration_Transaction(IEnumerable<tblHCERegistration_Transaction> objtblHCERegistration_Transaction);
void UpdatetblHCERegistration_Transaction(tblHCERegistration_Transaction objtblHCERegistration_Transaction);
void DeletetblHCERegistration_Transaction(tblHCERegistration_Transaction objtblHCERegistration_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
