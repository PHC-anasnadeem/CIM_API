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
public interface ILAP_Offsite_DataService : IDisposable
{
 IEnumerable<LAP_Offsite_Data> GetLAP_Offsite_Datas();
IQueryable<LAP_Offsite_Data> GetLAP_Offsite_Datas(Expression<Func<LAP_Offsite_Data, bool>> where);
LAP_Offsite_Data GetLAP_Offsite_DataById(int id);
void InsertLAP_Offsite_Data(LAP_Offsite_Data objLAP_Offsite_Data);
void InsertBulkLAP_Offsite_Data(IEnumerable<LAP_Offsite_Data> objLAP_Offsite_Data);
void UpdateLAP_Offsite_Data(LAP_Offsite_Data objLAP_Offsite_Data);
void DeleteLAP_Offsite_Data(LAP_Offsite_Data objLAP_Offsite_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
