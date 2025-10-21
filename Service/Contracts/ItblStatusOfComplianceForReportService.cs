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
public interface ItblStatusOfComplianceForReportService : IDisposable
{
 IEnumerable<tblStatusOfComplianceForReport> GettblStatusOfComplianceForReports();
IQueryable<tblStatusOfComplianceForReport> GettblStatusOfComplianceForReports(Expression<Func<tblStatusOfComplianceForReport, bool>> where);
tblStatusOfComplianceForReport GettblStatusOfComplianceForReportById(int id);
void InserttblStatusOfComplianceForReport(tblStatusOfComplianceForReport objtblStatusOfComplianceForReport);
void InsertBulktblStatusOfComplianceForReport(IEnumerable<tblStatusOfComplianceForReport> objtblStatusOfComplianceForReport);
void UpdatetblStatusOfComplianceForReport(tblStatusOfComplianceForReport objtblStatusOfComplianceForReport);
void DeletetblStatusOfComplianceForReport(tblStatusOfComplianceForReport objtblStatusOfComplianceForReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
