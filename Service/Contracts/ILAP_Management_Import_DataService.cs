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
public interface ILAP_Management_Import_DataService : IDisposable
{
 IEnumerable<LAP_Management_Import_Data> GetLAP_Management_Import_Datas();
IQueryable<LAP_Management_Import_Data> GetLAP_Management_Import_Datas(Expression<Func<LAP_Management_Import_Data, bool>> where);
LAP_Management_Import_Data GetLAP_Management_Import_DataById(int id);
void InsertLAP_Management_Import_Data(LAP_Management_Import_Data objLAP_Management_Import_Data);
void InsertBulkLAP_Management_Import_Data(IEnumerable<LAP_Management_Import_Data> objLAP_Management_Import_Data);
void UpdateLAP_Management_Import_Data(LAP_Management_Import_Data objLAP_Management_Import_Data);
void DeleteLAP_Management_Import_Data(LAP_Management_Import_Data objLAP_Management_Import_Data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
