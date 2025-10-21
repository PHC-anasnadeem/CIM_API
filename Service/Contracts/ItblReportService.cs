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
public interface ItblReportService : IDisposable
{
 IEnumerable<tblReport> GettblReports();
IQueryable<tblReport> GettblReports(Expression<Func<tblReport, bool>> where);
tblReport GettblReportById(int id);
void InserttblReport(tblReport objtblReport);
void InsertBulktblReport(IEnumerable<tblReport> objtblReport);
void UpdatetblReport(tblReport objtblReport);
void DeletetblReport(tblReport objtblReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
