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
public interface ILAP_Equipment_Import_DataService : IDisposable
{
 IEnumerable<LAP_Equipment_Import_Data> GetLAP_Equipment_Import_Datas();
IQueryable<LAP_Equipment_Import_Data> GetLAP_Equipment_Import_Datas(Expression<Func<LAP_Equipment_Import_Data, bool>> where);
LAP_Equipment_Import_Data GetLAP_Equipment_Import_DataById(int id);
void InsertLAP_Equipment_Import_Data(LAP_Equipment_Import_Data objLAP_Equipment_Import_Data);
void InsertBulkLAP_Equipment_Import_Data(IEnumerable<LAP_Equipment_Import_Data> objLAP_Equipment_Import_Data);
void UpdateLAP_Equipment_Import_Data(LAP_Equipment_Import_Data objLAP_Equipment_Import_Data);
void DeleteLAP_Equipment_Import_Data(LAP_Equipment_Import_Data objLAP_Equipment_Import_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
