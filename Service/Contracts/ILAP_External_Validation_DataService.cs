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
public interface ILAP_External_Validation_DataService : IDisposable
{
 IEnumerable<LAP_External_Validation_Data> GetLAP_External_Validation_Datas();
IQueryable<LAP_External_Validation_Data> GetLAP_External_Validation_Datas(Expression<Func<LAP_External_Validation_Data, bool>> where);
LAP_External_Validation_Data GetLAP_External_Validation_DataById(int id);
void InsertLAP_External_Validation_Data(LAP_External_Validation_Data objLAP_External_Validation_Data);
void InsertBulkLAP_External_Validation_Data(IEnumerable<LAP_External_Validation_Data> objLAP_External_Validation_Data);
void UpdateLAP_External_Validation_Data(LAP_External_Validation_Data objLAP_External_Validation_Data);
void DeleteLAP_External_Validation_Data(LAP_External_Validation_Data objLAP_External_Validation_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
