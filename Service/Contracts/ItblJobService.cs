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
public interface ItblJobService : IDisposable
{
 IEnumerable<tblJob> GettblJobs();
IQueryable<tblJob> GettblJobs(Expression<Func<tblJob, bool>> where);
tblJob GettblJobById(int id);
void InserttblJob(tblJob objtblJob);
void InsertBulktblJob(IEnumerable<tblJob> objtblJob);
void UpdatetblJob(tblJob objtblJob);
void DeletetblJob(tblJob objtblJob);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
