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
public interface IlatestStatuService : IDisposable
{
 IEnumerable<latestStatu> GetlatestStatus();
IQueryable<latestStatu> GetlatestStatus(Expression<Func<latestStatu, bool>> where);
latestStatu GetlatestStatuById(int id);
void InsertlatestStatu(latestStatu objlatestStatu);
void InsertBulklatestStatu(IEnumerable<latestStatu> objlatestStatu);
void UpdatelatestStatu(latestStatu objlatestStatu);
void DeletelatestStatu(latestStatu objlatestStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
