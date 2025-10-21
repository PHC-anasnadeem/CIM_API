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
public interface Ivw_GetCensus_History_PHC_DataService : IDisposable
{
 IEnumerable<vw_GetCensus_History_PHC_Data> Getvw_GetCensus_History_PHC_Datas();
IQueryable<vw_GetCensus_History_PHC_Data> Getvw_GetCensus_History_PHC_Datas(Expression<Func<vw_GetCensus_History_PHC_Data, bool>> where);
vw_GetCensus_History_PHC_Data Getvw_GetCensus_History_PHC_DataById(int id);
void Insertvw_GetCensus_History_PHC_Data(vw_GetCensus_History_PHC_Data objvw_GetCensus_History_PHC_Data);
void InsertBulkvw_GetCensus_History_PHC_Data(IEnumerable<vw_GetCensus_History_PHC_Data> objvw_GetCensus_History_PHC_Data);
void Updatevw_GetCensus_History_PHC_Data(vw_GetCensus_History_PHC_Data objvw_GetCensus_History_PHC_Data);
void Deletevw_GetCensus_History_PHC_Data(vw_GetCensus_History_PHC_Data objvw_GetCensus_History_PHC_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
