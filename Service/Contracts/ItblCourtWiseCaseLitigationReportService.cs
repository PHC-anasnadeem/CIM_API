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
public interface ItblCourtWiseCaseLitigationReportService : IDisposable
{
 IEnumerable<tblCourtWiseCaseLitigationReport> GettblCourtWiseCaseLitigationReports();
IQueryable<tblCourtWiseCaseLitigationReport> GettblCourtWiseCaseLitigationReports(Expression<Func<tblCourtWiseCaseLitigationReport, bool>> where);
tblCourtWiseCaseLitigationReport GettblCourtWiseCaseLitigationReportById(int id);
void InserttblCourtWiseCaseLitigationReport(tblCourtWiseCaseLitigationReport objtblCourtWiseCaseLitigationReport);
void InsertBulktblCourtWiseCaseLitigationReport(IEnumerable<tblCourtWiseCaseLitigationReport> objtblCourtWiseCaseLitigationReport);
void UpdatetblCourtWiseCaseLitigationReport(tblCourtWiseCaseLitigationReport objtblCourtWiseCaseLitigationReport);
void DeletetblCourtWiseCaseLitigationReport(tblCourtWiseCaseLitigationReport objtblCourtWiseCaseLitigationReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
