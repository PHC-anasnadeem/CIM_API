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
public interface ItblAQCDisposalReportService : IDisposable
{
 IEnumerable<tblAQCDisposalReport> GettblAQCDisposalReports();
IQueryable<tblAQCDisposalReport> GettblAQCDisposalReports(Expression<Func<tblAQCDisposalReport, bool>> where);
tblAQCDisposalReport GettblAQCDisposalReportById(int id);
void InserttblAQCDisposalReport(tblAQCDisposalReport objtblAQCDisposalReport);
void InsertBulktblAQCDisposalReport(IEnumerable<tblAQCDisposalReport> objtblAQCDisposalReport);
void UpdatetblAQCDisposalReport(tblAQCDisposalReport objtblAQCDisposalReport);
void DeletetblAQCDisposalReport(tblAQCDisposalReport objtblAQCDisposalReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
