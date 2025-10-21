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
public interface ItblComplaint_caseReportService : IDisposable
{
 IEnumerable<tblComplaint_caseReport> GettblComplaint_caseReports();
IQueryable<tblComplaint_caseReport> GettblComplaint_caseReports(Expression<Func<tblComplaint_caseReport, bool>> where);
tblComplaint_caseReport GettblComplaint_caseReportById(int id);
void InserttblComplaint_caseReport(tblComplaint_caseReport objtblComplaint_caseReport);
void InsertBulktblComplaint_caseReport(IEnumerable<tblComplaint_caseReport> objtblComplaint_caseReport);
void UpdatetblComplaint_caseReport(tblComplaint_caseReport objtblComplaint_caseReport);
void DeletetblComplaint_caseReport(tblComplaint_caseReport objtblComplaint_caseReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
