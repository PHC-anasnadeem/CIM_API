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
public interface ILAP_Staff_Summery_DataService : IDisposable
{
 IEnumerable<LAP_Staff_Summery_Data> GetLAP_Staff_Summery_Datas();
IQueryable<LAP_Staff_Summery_Data> GetLAP_Staff_Summery_Datas(Expression<Func<LAP_Staff_Summery_Data, bool>> where);
LAP_Staff_Summery_Data GetLAP_Staff_Summery_DataById(int id);
void InsertLAP_Staff_Summery_Data(LAP_Staff_Summery_Data objLAP_Staff_Summery_Data);
void InsertBulkLAP_Staff_Summery_Data(IEnumerable<LAP_Staff_Summery_Data> objLAP_Staff_Summery_Data);
void UpdateLAP_Staff_Summery_Data(LAP_Staff_Summery_Data objLAP_Staff_Summery_Data);
void DeleteLAP_Staff_Summery_Data(LAP_Staff_Summery_Data objLAP_Staff_Summery_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
