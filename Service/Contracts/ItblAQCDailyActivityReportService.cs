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
public interface ItblAQCDailyActivityReportService : IDisposable
{
 IEnumerable<tblAQCDailyActivityReport> GettblAQCDailyActivityReports();
IQueryable<tblAQCDailyActivityReport> GettblAQCDailyActivityReports(Expression<Func<tblAQCDailyActivityReport, bool>> where);
tblAQCDailyActivityReport GettblAQCDailyActivityReportById(int id);
void InserttblAQCDailyActivityReport(tblAQCDailyActivityReport objtblAQCDailyActivityReport);
void InsertBulktblAQCDailyActivityReport(IEnumerable<tblAQCDailyActivityReport> objtblAQCDailyActivityReport);
void UpdatetblAQCDailyActivityReport(tblAQCDailyActivityReport objtblAQCDailyActivityReport);
void DeletetblAQCDailyActivityReport(tblAQCDailyActivityReport objtblAQCDailyActivityReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
