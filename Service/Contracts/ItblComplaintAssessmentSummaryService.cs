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
public interface ItblComplaintAssessmentSummaryService : IDisposable
{
 IEnumerable<tblComplaintAssessmentSummary> GettblComplaintAssessmentSummarys();
IQueryable<tblComplaintAssessmentSummary> GettblComplaintAssessmentSummarys(Expression<Func<tblComplaintAssessmentSummary, bool>> where);
tblComplaintAssessmentSummary GettblComplaintAssessmentSummaryById(int id);
void InserttblComplaintAssessmentSummary(tblComplaintAssessmentSummary objtblComplaintAssessmentSummary);
void InsertBulktblComplaintAssessmentSummary(IEnumerable<tblComplaintAssessmentSummary> objtblComplaintAssessmentSummary);
void UpdatetblComplaintAssessmentSummary(tblComplaintAssessmentSummary objtblComplaintAssessmentSummary);
void DeletetblComplaintAssessmentSummary(tblComplaintAssessmentSummary objtblComplaintAssessmentSummary);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
