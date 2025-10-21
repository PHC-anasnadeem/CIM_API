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
public interface IPL_Date_Update_7thJan2022_Service : IDisposable
{
 IEnumerable<PL_Date_Update_7thJan2022_> GetPL_Date_Update_7thJan2022_s();
IQueryable<PL_Date_Update_7thJan2022_> GetPL_Date_Update_7thJan2022_s(Expression<Func<PL_Date_Update_7thJan2022_, bool>> where);
PL_Date_Update_7thJan2022_ GetPL_Date_Update_7thJan2022_ById(int id);
void InsertPL_Date_Update_7thJan2022_(PL_Date_Update_7thJan2022_ objPL_Date_Update_7thJan2022_);
void InsertBulkPL_Date_Update_7thJan2022_(IEnumerable<PL_Date_Update_7thJan2022_> objPL_Date_Update_7thJan2022_);
void UpdatePL_Date_Update_7thJan2022_(PL_Date_Update_7thJan2022_ objPL_Date_Update_7thJan2022_);
void DeletePL_Date_Update_7thJan2022_(PL_Date_Update_7thJan2022_ objPL_Date_Update_7thJan2022_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
