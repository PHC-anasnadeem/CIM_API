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
public interface ILAP_Machinery_ListService : IDisposable
{
 IEnumerable<LAP_Machinery_List> GetLAP_Machinery_Lists();
IQueryable<LAP_Machinery_List> GetLAP_Machinery_Lists(Expression<Func<LAP_Machinery_List, bool>> where);
LAP_Machinery_List GetLAP_Machinery_ListById(int id);
void InsertLAP_Machinery_List(LAP_Machinery_List objLAP_Machinery_List);
void InsertBulkLAP_Machinery_List(IEnumerable<LAP_Machinery_List> objLAP_Machinery_List);
void UpdateLAP_Machinery_List(LAP_Machinery_List objLAP_Machinery_List);
void DeleteLAP_Machinery_List(LAP_Machinery_List objLAP_Machinery_List);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
