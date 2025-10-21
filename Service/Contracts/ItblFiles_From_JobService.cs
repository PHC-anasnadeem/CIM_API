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
public interface ItblFiles_From_JobService : IDisposable
{
 IEnumerable<tblFiles_From_Job> GettblFiles_From_Jobs();
IQueryable<tblFiles_From_Job> GettblFiles_From_Jobs(Expression<Func<tblFiles_From_Job, bool>> where);
tblFiles_From_Job GettblFiles_From_JobById(int id);
void InserttblFiles_From_Job(tblFiles_From_Job objtblFiles_From_Job);
void InsertBulktblFiles_From_Job(IEnumerable<tblFiles_From_Job> objtblFiles_From_Job);
void UpdatetblFiles_From_Job(tblFiles_From_Job objtblFiles_From_Job);
void DeletetblFiles_From_Job(tblFiles_From_Job objtblFiles_From_Job);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
