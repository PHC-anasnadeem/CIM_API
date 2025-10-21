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
public interface ItblCaseWorkerReportService : IDisposable
{
 IEnumerable<tblCaseWorkerReport> GettblCaseWorkerReports();
IQueryable<tblCaseWorkerReport> GettblCaseWorkerReports(Expression<Func<tblCaseWorkerReport, bool>> where);
tblCaseWorkerReport GettblCaseWorkerReportById(int id);
void InserttblCaseWorkerReport(tblCaseWorkerReport objtblCaseWorkerReport);
void InsertBulktblCaseWorkerReport(IEnumerable<tblCaseWorkerReport> objtblCaseWorkerReport);
void UpdatetblCaseWorkerReport(tblCaseWorkerReport objtblCaseWorkerReport);
void DeletetblCaseWorkerReport(tblCaseWorkerReport objtblCaseWorkerReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
