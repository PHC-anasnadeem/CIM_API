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
public interface ItblHSPForReportService : IDisposable
{
 IEnumerable<tblHSPForReport> GettblHSPForReports();
IQueryable<tblHSPForReport> GettblHSPForReports(Expression<Func<tblHSPForReport, bool>> where);
tblHSPForReport GettblHSPForReportById(int id);
void InserttblHSPForReport(tblHSPForReport objtblHSPForReport);
void InsertBulktblHSPForReport(IEnumerable<tblHSPForReport> objtblHSPForReport);
void UpdatetblHSPForReport(tblHSPForReport objtblHSPForReport);
void DeletetblHSPForReport(tblHSPForReport objtblHSPForReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
