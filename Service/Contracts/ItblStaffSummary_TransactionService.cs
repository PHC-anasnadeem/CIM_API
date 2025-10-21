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
public interface ItblStaffSummary_TransactionService : IDisposable
{
 IEnumerable<tblStaffSummary_Transaction> GettblStaffSummary_Transactions();
IQueryable<tblStaffSummary_Transaction> GettblStaffSummary_Transactions(Expression<Func<tblStaffSummary_Transaction, bool>> where);
tblStaffSummary_Transaction GettblStaffSummary_TransactionById(int id);
void InserttblStaffSummary_Transaction(tblStaffSummary_Transaction objtblStaffSummary_Transaction);
void InsertBulktblStaffSummary_Transaction(IEnumerable<tblStaffSummary_Transaction> objtblStaffSummary_Transaction);
void UpdatetblStaffSummary_Transaction(tblStaffSummary_Transaction objtblStaffSummary_Transaction);
void DeletetblStaffSummary_Transaction(tblStaffSummary_Transaction objtblStaffSummary_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
