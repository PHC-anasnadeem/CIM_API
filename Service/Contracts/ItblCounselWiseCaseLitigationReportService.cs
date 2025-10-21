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
public interface ItblCounselWiseCaseLitigationReportService : IDisposable
{
 IEnumerable<tblCounselWiseCaseLitigationReport> GettblCounselWiseCaseLitigationReports();
IQueryable<tblCounselWiseCaseLitigationReport> GettblCounselWiseCaseLitigationReports(Expression<Func<tblCounselWiseCaseLitigationReport, bool>> where);
tblCounselWiseCaseLitigationReport GettblCounselWiseCaseLitigationReportById(int id);
void InserttblCounselWiseCaseLitigationReport(tblCounselWiseCaseLitigationReport objtblCounselWiseCaseLitigationReport);
void InsertBulktblCounselWiseCaseLitigationReport(IEnumerable<tblCounselWiseCaseLitigationReport> objtblCounselWiseCaseLitigationReport);
void UpdatetblCounselWiseCaseLitigationReport(tblCounselWiseCaseLitigationReport objtblCounselWiseCaseLitigationReport);
void DeletetblCounselWiseCaseLitigationReport(tblCounselWiseCaseLitigationReport objtblCounselWiseCaseLitigationReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
