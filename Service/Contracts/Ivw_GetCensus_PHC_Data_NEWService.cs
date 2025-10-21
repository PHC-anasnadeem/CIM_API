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
public interface Ivw_GetCensus_PHC_Data_NEWService : IDisposable
{
 IEnumerable<vw_GetCensus_PHC_Data_NEW> Getvw_GetCensus_PHC_Data_NEWs();
IQueryable<vw_GetCensus_PHC_Data_NEW> Getvw_GetCensus_PHC_Data_NEWs(Expression<Func<vw_GetCensus_PHC_Data_NEW, bool>> where);
vw_GetCensus_PHC_Data_NEW Getvw_GetCensus_PHC_Data_NEWById(int id);
void Insertvw_GetCensus_PHC_Data_NEW(vw_GetCensus_PHC_Data_NEW objvw_GetCensus_PHC_Data_NEW);
void InsertBulkvw_GetCensus_PHC_Data_NEW(IEnumerable<vw_GetCensus_PHC_Data_NEW> objvw_GetCensus_PHC_Data_NEW);
void Updatevw_GetCensus_PHC_Data_NEW(vw_GetCensus_PHC_Data_NEW objvw_GetCensus_PHC_Data_NEW);
void Deletevw_GetCensus_PHC_Data_NEW(vw_GetCensus_PHC_Data_NEW objvw_GetCensus_PHC_Data_NEW);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
