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
public interface Ivw_GetDataFromCensusForNewAppService : IDisposable
{
 IEnumerable<vw_GetDataFromCensusForNewApp> Getvw_GetDataFromCensusForNewApps();
IQueryable<vw_GetDataFromCensusForNewApp> Getvw_GetDataFromCensusForNewApps(Expression<Func<vw_GetDataFromCensusForNewApp, bool>> where);
vw_GetDataFromCensusForNewApp Getvw_GetDataFromCensusForNewAppById(int id);
void Insertvw_GetDataFromCensusForNewApp(vw_GetDataFromCensusForNewApp objvw_GetDataFromCensusForNewApp);
void InsertBulkvw_GetDataFromCensusForNewApp(IEnumerable<vw_GetDataFromCensusForNewApp> objvw_GetDataFromCensusForNewApp);
void Updatevw_GetDataFromCensusForNewApp(vw_GetDataFromCensusForNewApp objvw_GetDataFromCensusForNewApp);
void Deletevw_GetDataFromCensusForNewApp(vw_GetDataFromCensusForNewApp objvw_GetDataFromCensusForNewApp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
