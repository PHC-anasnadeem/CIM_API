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
public interface ItblStaffSummaryService : IDisposable
{
 IEnumerable<tblStaffSummary> GettblStaffSummarys();
IQueryable<tblStaffSummary> GettblStaffSummarys(Expression<Func<tblStaffSummary, bool>> where);
tblStaffSummary GettblStaffSummaryById(int id);
void InserttblStaffSummary(tblStaffSummary objtblStaffSummary);
void InsertBulktblStaffSummary(IEnumerable<tblStaffSummary> objtblStaffSummary);
void UpdatetblStaffSummary(tblStaffSummary objtblStaffSummary);
void DeletetblStaffSummary(tblStaffSummary objtblStaffSummary);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
