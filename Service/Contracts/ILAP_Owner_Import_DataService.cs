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
public interface ILAP_Owner_Import_DataService : IDisposable
{
 IEnumerable<LAP_Owner_Import_Data> GetLAP_Owner_Import_Datas();
IQueryable<LAP_Owner_Import_Data> GetLAP_Owner_Import_Datas(Expression<Func<LAP_Owner_Import_Data, bool>> where);
LAP_Owner_Import_Data GetLAP_Owner_Import_DataById(int id);
void InsertLAP_Owner_Import_Data(LAP_Owner_Import_Data objLAP_Owner_Import_Data);
void InsertBulkLAP_Owner_Import_Data(IEnumerable<LAP_Owner_Import_Data> objLAP_Owner_Import_Data);
void UpdateLAP_Owner_Import_Data(LAP_Owner_Import_Data objLAP_Owner_Import_Data);
void DeleteLAP_Owner_Import_Data(LAP_Owner_Import_Data objLAP_Owner_Import_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
