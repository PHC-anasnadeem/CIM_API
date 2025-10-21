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
public interface ItblStageWiseCaseLitigationReportService : IDisposable
{
 IEnumerable<tblStageWiseCaseLitigationReport> GettblStageWiseCaseLitigationReports();
IQueryable<tblStageWiseCaseLitigationReport> GettblStageWiseCaseLitigationReports(Expression<Func<tblStageWiseCaseLitigationReport, bool>> where);
tblStageWiseCaseLitigationReport GettblStageWiseCaseLitigationReportById(int id);
void InserttblStageWiseCaseLitigationReport(tblStageWiseCaseLitigationReport objtblStageWiseCaseLitigationReport);
void InsertBulktblStageWiseCaseLitigationReport(IEnumerable<tblStageWiseCaseLitigationReport> objtblStageWiseCaseLitigationReport);
void UpdatetblStageWiseCaseLitigationReport(tblStageWiseCaseLitigationReport objtblStageWiseCaseLitigationReport);
void DeletetblStageWiseCaseLitigationReport(tblStageWiseCaseLitigationReport objtblStageWiseCaseLitigationReport);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
