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
public interface ISheet1_Service : IDisposable
{
 IEnumerable<Sheet1_> GetSheet1_s();
IQueryable<Sheet1_> GetSheet1_s(Expression<Func<Sheet1_, bool>> where);
Sheet1_ GetSheet1_ById(int id);
void InsertSheet1_(Sheet1_ objSheet1_);
void InsertBulkSheet1_(IEnumerable<Sheet1_> objSheet1_);
void UpdateSheet1_(Sheet1_ objSheet1_);
void DeleteSheet1_(Sheet1_ objSheet1_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
