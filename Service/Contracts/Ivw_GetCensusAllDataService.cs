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
public interface Ivw_GetCensusAllDataService : IDisposable
{
 IEnumerable<vw_GetCensusAllData> Getvw_GetCensusAllDatas();
IQueryable<vw_GetCensusAllData> Getvw_GetCensusAllDatas(Expression<Func<vw_GetCensusAllData, bool>> where);
vw_GetCensusAllData Getvw_GetCensusAllDataById(int id);
void Insertvw_GetCensusAllData(vw_GetCensusAllData objvw_GetCensusAllData);
void InsertBulkvw_GetCensusAllData(IEnumerable<vw_GetCensusAllData> objvw_GetCensusAllData);
void Updatevw_GetCensusAllData(vw_GetCensusAllData objvw_GetCensusAllData);
void Deletevw_GetCensusAllData(vw_GetCensusAllData objvw_GetCensusAllData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
