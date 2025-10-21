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
public interface Ivw_Search_ChallanService : IDisposable
{
 IEnumerable<vw_Search_Challan> Getvw_Search_Challans();
IQueryable<vw_Search_Challan> Getvw_Search_Challans(Expression<Func<vw_Search_Challan, bool>> where);
vw_Search_Challan Getvw_Search_ChallanById(int id);
void Insertvw_Search_Challan(vw_Search_Challan objvw_Search_Challan);
void InsertBulkvw_Search_Challan(IEnumerable<vw_Search_Challan> objvw_Search_Challan);
void Updatevw_Search_Challan(vw_Search_Challan objvw_Search_Challan);
void Deletevw_Search_Challan(vw_Search_Challan objvw_Search_Challan);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
