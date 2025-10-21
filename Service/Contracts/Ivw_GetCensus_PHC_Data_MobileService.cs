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
public interface Ivw_GetCensus_PHC_Data_MobileService : IDisposable
{
 IEnumerable<vw_GetCensus_PHC_Data_Mobile> Getvw_GetCensus_PHC_Data_Mobiles();
IQueryable<vw_GetCensus_PHC_Data_Mobile> Getvw_GetCensus_PHC_Data_Mobiles(Expression<Func<vw_GetCensus_PHC_Data_Mobile, bool>> where);
vw_GetCensus_PHC_Data_Mobile Getvw_GetCensus_PHC_Data_MobileById(int id);
void Insertvw_GetCensus_PHC_Data_Mobile(vw_GetCensus_PHC_Data_Mobile objvw_GetCensus_PHC_Data_Mobile);
void InsertBulkvw_GetCensus_PHC_Data_Mobile(IEnumerable<vw_GetCensus_PHC_Data_Mobile> objvw_GetCensus_PHC_Data_Mobile);
void Updatevw_GetCensus_PHC_Data_Mobile(vw_GetCensus_PHC_Data_Mobile objvw_GetCensus_PHC_Data_Mobile);
void Deletevw_GetCensus_PHC_Data_Mobile(vw_GetCensus_PHC_Data_Mobile objvw_GetCensus_PHC_Data_Mobile);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
