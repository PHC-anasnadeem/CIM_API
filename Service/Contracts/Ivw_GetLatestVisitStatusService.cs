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
public interface Ivw_GetLatestVisitStatusService : IDisposable
{
 IEnumerable<vw_GetLatestVisitStatus> Getvw_GetLatestVisitStatuss();
IQueryable<vw_GetLatestVisitStatus> Getvw_GetLatestVisitStatuss(Expression<Func<vw_GetLatestVisitStatus, bool>> where);
vw_GetLatestVisitStatus Getvw_GetLatestVisitStatusById(int id);
void Insertvw_GetLatestVisitStatus(vw_GetLatestVisitStatus objvw_GetLatestVisitStatus);
void InsertBulkvw_GetLatestVisitStatus(IEnumerable<vw_GetLatestVisitStatus> objvw_GetLatestVisitStatus);
void Updatevw_GetLatestVisitStatus(vw_GetLatestVisitStatus objvw_GetLatestVisitStatus);
void Deletevw_GetLatestVisitStatus(vw_GetLatestVisitStatus objvw_GetLatestVisitStatus);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
