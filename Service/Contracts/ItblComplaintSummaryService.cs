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
public interface ItblComplaintSummaryService : IDisposable
{
 IEnumerable<tblComplaintSummary> GettblComplaintSummarys();
IQueryable<tblComplaintSummary> GettblComplaintSummarys(Expression<Func<tblComplaintSummary, bool>> where);
tblComplaintSummary GettblComplaintSummaryById(int id);
void InserttblComplaintSummary(tblComplaintSummary objtblComplaintSummary);
void InsertBulktblComplaintSummary(IEnumerable<tblComplaintSummary> objtblComplaintSummary);
void UpdatetblComplaintSummary(tblComplaintSummary objtblComplaintSummary);
void DeletetblComplaintSummary(tblComplaintSummary objtblComplaintSummary);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
