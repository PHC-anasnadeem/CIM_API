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
public interface ItblJobs_NewService : IDisposable
{
 IEnumerable<tblJobs_New> GettblJobs_News();
IQueryable<tblJobs_New> GettblJobs_News(Expression<Func<tblJobs_New, bool>> where);
tblJobs_New GettblJobs_NewById(int id);
void InserttblJobs_New(tblJobs_New objtblJobs_New);
void InsertBulktblJobs_New(IEnumerable<tblJobs_New> objtblJobs_New);
void UpdatetblJobs_New(tblJobs_New objtblJobs_New);
void DeletetblJobs_New(tblJobs_New objtblJobs_New);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
