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
public interface ILAP_Services_ListService : IDisposable
{
 IEnumerable<LAP_Services_List> GetLAP_Services_Lists();
IQueryable<LAP_Services_List> GetLAP_Services_Lists(Expression<Func<LAP_Services_List, bool>> where);
LAP_Services_List GetLAP_Services_ListById(int id);
void InsertLAP_Services_List(LAP_Services_List objLAP_Services_List);
void InsertBulkLAP_Services_List(IEnumerable<LAP_Services_List> objLAP_Services_List);
void UpdateLAP_Services_List(LAP_Services_List objLAP_Services_List);
void DeleteLAP_Services_List(LAP_Services_List objLAP_Services_List);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
