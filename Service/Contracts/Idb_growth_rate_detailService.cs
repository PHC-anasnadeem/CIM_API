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
public interface Idb_growth_rate_detailService : IDisposable
{
 IEnumerable<db_growth_rate_detail> Getdb_growth_rate_details();
IQueryable<db_growth_rate_detail> Getdb_growth_rate_details(Expression<Func<db_growth_rate_detail, bool>> where);
db_growth_rate_detail Getdb_growth_rate_detailById(int id);
void Insertdb_growth_rate_detail(db_growth_rate_detail objdb_growth_rate_detail);
void InsertBulkdb_growth_rate_detail(IEnumerable<db_growth_rate_detail> objdb_growth_rate_detail);
void Updatedb_growth_rate_detail(db_growth_rate_detail objdb_growth_rate_detail);
void Deletedb_growth_rate_detail(db_growth_rate_detail objdb_growth_rate_detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
