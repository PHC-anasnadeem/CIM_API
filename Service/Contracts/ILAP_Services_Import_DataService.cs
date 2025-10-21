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
public interface ILAP_Services_Import_DataService : IDisposable
{
 IEnumerable<LAP_Services_Import_Data> GetLAP_Services_Import_Datas();
IQueryable<LAP_Services_Import_Data> GetLAP_Services_Import_Datas(Expression<Func<LAP_Services_Import_Data, bool>> where);
LAP_Services_Import_Data GetLAP_Services_Import_DataById(int id);
void InsertLAP_Services_Import_Data(LAP_Services_Import_Data objLAP_Services_Import_Data);
void InsertBulkLAP_Services_Import_Data(IEnumerable<LAP_Services_Import_Data> objLAP_Services_Import_Data);
void UpdateLAP_Services_Import_Data(LAP_Services_Import_Data objLAP_Services_Import_Data);
void DeleteLAP_Services_Import_Data(LAP_Services_Import_Data objLAP_Services_Import_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
