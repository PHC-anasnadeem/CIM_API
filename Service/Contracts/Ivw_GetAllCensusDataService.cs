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
public interface Ivw_GetAllCensusDataService : IDisposable
{
 IEnumerable<vw_GetAllCensusData> Getvw_GetAllCensusDatas();
IQueryable<vw_GetAllCensusData> Getvw_GetAllCensusDatas(Expression<Func<vw_GetAllCensusData, bool>> where);
vw_GetAllCensusData Getvw_GetAllCensusDataById(int id);
void Insertvw_GetAllCensusData(vw_GetAllCensusData objvw_GetAllCensusData);
void InsertBulkvw_GetAllCensusData(IEnumerable<vw_GetAllCensusData> objvw_GetAllCensusData);
void Updatevw_GetAllCensusData(vw_GetAllCensusData objvw_GetAllCensusData);
void Deletevw_GetAllCensusData(vw_GetAllCensusData objvw_GetAllCensusData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
