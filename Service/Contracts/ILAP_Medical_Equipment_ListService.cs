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
public interface ILAP_Medical_Equipment_ListService : IDisposable
{
 IEnumerable<LAP_Medical_Equipment_List> GetLAP_Medical_Equipment_Lists();
IQueryable<LAP_Medical_Equipment_List> GetLAP_Medical_Equipment_Lists(Expression<Func<LAP_Medical_Equipment_List, bool>> where);
LAP_Medical_Equipment_List GetLAP_Medical_Equipment_ListById(int id);
void InsertLAP_Medical_Equipment_List(LAP_Medical_Equipment_List objLAP_Medical_Equipment_List);
void InsertBulkLAP_Medical_Equipment_List(IEnumerable<LAP_Medical_Equipment_List> objLAP_Medical_Equipment_List);
void UpdateLAP_Medical_Equipment_List(LAP_Medical_Equipment_List objLAP_Medical_Equipment_List);
void DeleteLAP_Medical_Equipment_List(LAP_Medical_Equipment_List objLAP_Medical_Equipment_List);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
