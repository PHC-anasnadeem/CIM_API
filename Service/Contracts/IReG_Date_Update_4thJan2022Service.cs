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
public interface IReG_Date_Update_4thJan2022Service : IDisposable
{
 IEnumerable<ReG_Date_Update_4thJan2022> GetReG_Date_Update_4thJan2022s();
IQueryable<ReG_Date_Update_4thJan2022> GetReG_Date_Update_4thJan2022s(Expression<Func<ReG_Date_Update_4thJan2022, bool>> where);
ReG_Date_Update_4thJan2022 GetReG_Date_Update_4thJan2022ById(int id);
void InsertReG_Date_Update_4thJan2022(ReG_Date_Update_4thJan2022 objReG_Date_Update_4thJan2022);
void InsertBulkReG_Date_Update_4thJan2022(IEnumerable<ReG_Date_Update_4thJan2022> objReG_Date_Update_4thJan2022);
void UpdateReG_Date_Update_4thJan2022(ReG_Date_Update_4thJan2022 objReG_Date_Update_4thJan2022);
void DeleteReG_Date_Update_4thJan2022(ReG_Date_Update_4thJan2022 objReG_Date_Update_4thJan2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
