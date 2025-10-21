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
public interface Ivw_GetPHC_CensusCombineDataService : IDisposable
{
 IEnumerable<vw_GetPHC_CensusCombineData> Getvw_GetPHC_CensusCombineDatas();
IQueryable<vw_GetPHC_CensusCombineData> Getvw_GetPHC_CensusCombineDatas(Expression<Func<vw_GetPHC_CensusCombineData, bool>> where);
vw_GetPHC_CensusCombineData Getvw_GetPHC_CensusCombineDataById(int id);
void Insertvw_GetPHC_CensusCombineData(vw_GetPHC_CensusCombineData objvw_GetPHC_CensusCombineData);
void InsertBulkvw_GetPHC_CensusCombineData(IEnumerable<vw_GetPHC_CensusCombineData> objvw_GetPHC_CensusCombineData);
void Updatevw_GetPHC_CensusCombineData(vw_GetPHC_CensusCombineData objvw_GetPHC_CensusCombineData);
void Deletevw_GetPHC_CensusCombineData(vw_GetPHC_CensusCombineData objvw_GetPHC_CensusCombineData);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
