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
public interface ItblHearingSchedulerService : IDisposable
{
 IEnumerable<tblHearingScheduler> GettblHearingSchedulers();
IQueryable<tblHearingScheduler> GettblHearingSchedulers(Expression<Func<tblHearingScheduler, bool>> where);
tblHearingScheduler GettblHearingSchedulerById(int id);
void InserttblHearingScheduler(tblHearingScheduler objtblHearingScheduler);
void InsertBulktblHearingScheduler(IEnumerable<tblHearingScheduler> objtblHearingScheduler);
void UpdatetblHearingScheduler(tblHearingScheduler objtblHearingScheduler);
void DeletetblHearingScheduler(tblHearingScheduler objtblHearingScheduler);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
