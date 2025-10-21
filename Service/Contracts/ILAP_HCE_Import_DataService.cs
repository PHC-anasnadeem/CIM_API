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
public interface ILAP_HCE_Import_DataService : IDisposable
{
 IEnumerable<LAP_HCE_Import_Data> GetLAP_HCE_Import_Datas();
IQueryable<LAP_HCE_Import_Data> GetLAP_HCE_Import_Datas(Expression<Func<LAP_HCE_Import_Data, bool>> where);
LAP_HCE_Import_Data GetLAP_HCE_Import_DataById(int id);
void InsertLAP_HCE_Import_Data(LAP_HCE_Import_Data objLAP_HCE_Import_Data);
void InsertBulkLAP_HCE_Import_Data(IEnumerable<LAP_HCE_Import_Data> objLAP_HCE_Import_Data);
void UpdateLAP_HCE_Import_Data(LAP_HCE_Import_Data objLAP_HCE_Import_Data);
void DeleteLAP_HCE_Import_Data(LAP_HCE_Import_Data objLAP_HCE_Import_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
