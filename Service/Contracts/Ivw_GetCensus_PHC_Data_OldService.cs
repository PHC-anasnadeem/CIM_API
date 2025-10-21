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
public interface Ivw_GetCensus_PHC_Data_OldService : IDisposable
{
 IEnumerable<vw_GetCensus_PHC_Data_Old> Getvw_GetCensus_PHC_Data_Olds();
IQueryable<vw_GetCensus_PHC_Data_Old> Getvw_GetCensus_PHC_Data_Olds(Expression<Func<vw_GetCensus_PHC_Data_Old, bool>> where);
vw_GetCensus_PHC_Data_Old Getvw_GetCensus_PHC_Data_OldById(int id);
void Insertvw_GetCensus_PHC_Data_Old(vw_GetCensus_PHC_Data_Old objvw_GetCensus_PHC_Data_Old);
void InsertBulkvw_GetCensus_PHC_Data_Old(IEnumerable<vw_GetCensus_PHC_Data_Old> objvw_GetCensus_PHC_Data_Old);
void Updatevw_GetCensus_PHC_Data_Old(vw_GetCensus_PHC_Data_Old objvw_GetCensus_PHC_Data_Old);
void Deletevw_GetCensus_PHC_Data_Old(vw_GetCensus_PHC_Data_Old objvw_GetCensus_PHC_Data_Old);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
