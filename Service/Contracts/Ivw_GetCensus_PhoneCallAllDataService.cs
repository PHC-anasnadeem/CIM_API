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
public interface Ivw_GetCensus_PhoneCallAllDataService : IDisposable
{
 IEnumerable<vw_GetCensus_PhoneCallAllData> Getvw_GetCensus_PhoneCallAllDatas();
IQueryable<vw_GetCensus_PhoneCallAllData> Getvw_GetCensus_PhoneCallAllDatas(Expression<Func<vw_GetCensus_PhoneCallAllData, bool>> where);
vw_GetCensus_PhoneCallAllData Getvw_GetCensus_PhoneCallAllDataById(int id);
void Insertvw_GetCensus_PhoneCallAllData(vw_GetCensus_PhoneCallAllData objvw_GetCensus_PhoneCallAllData);
void InsertBulkvw_GetCensus_PhoneCallAllData(IEnumerable<vw_GetCensus_PhoneCallAllData> objvw_GetCensus_PhoneCallAllData);
void Updatevw_GetCensus_PhoneCallAllData(vw_GetCensus_PhoneCallAllData objvw_GetCensus_PhoneCallAllData);
void Deletevw_GetCensus_PhoneCallAllData(vw_GetCensus_PhoneCallAllData objvw_GetCensus_PhoneCallAllData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
