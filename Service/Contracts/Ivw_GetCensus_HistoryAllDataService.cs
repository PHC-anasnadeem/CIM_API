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
public interface Ivw_GetCensus_HistoryAllDataService : IDisposable
{
 IEnumerable<vw_GetCensus_HistoryAllData> Getvw_GetCensus_HistoryAllDatas();
IQueryable<vw_GetCensus_HistoryAllData> Getvw_GetCensus_HistoryAllDatas(Expression<Func<vw_GetCensus_HistoryAllData, bool>> where);
vw_GetCensus_HistoryAllData Getvw_GetCensus_HistoryAllDataById(int id);
void Insertvw_GetCensus_HistoryAllData(vw_GetCensus_HistoryAllData objvw_GetCensus_HistoryAllData);
void InsertBulkvw_GetCensus_HistoryAllData(IEnumerable<vw_GetCensus_HistoryAllData> objvw_GetCensus_HistoryAllData);
void Updatevw_GetCensus_HistoryAllData(vw_GetCensus_HistoryAllData objvw_GetCensus_HistoryAllData);
void Deletevw_GetCensus_HistoryAllData(vw_GetCensus_HistoryAllData objvw_GetCensus_HistoryAllData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
