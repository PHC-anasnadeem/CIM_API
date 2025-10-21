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
public interface ItblComplaintStatusReportService : IDisposable
{
 IEnumerable<tblComplaintStatusReport> GettblComplaintStatusReports();
IQueryable<tblComplaintStatusReport> GettblComplaintStatusReports(Expression<Func<tblComplaintStatusReport, bool>> where);
tblComplaintStatusReport GettblComplaintStatusReportById(int id);
void InserttblComplaintStatusReport(tblComplaintStatusReport objtblComplaintStatusReport);
void InsertBulktblComplaintStatusReport(IEnumerable<tblComplaintStatusReport> objtblComplaintStatusReport);
void UpdatetblComplaintStatusReport(tblComplaintStatusReport objtblComplaintStatusReport);
void DeletetblComplaintStatusReport(tblComplaintStatusReport objtblComplaintStatusReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
