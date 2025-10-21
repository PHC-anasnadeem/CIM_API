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
public interface Idb_growth_rateService : IDisposable
{
 IEnumerable<db_growth_rate> Getdb_growth_rates();
IQueryable<db_growth_rate> Getdb_growth_rates(Expression<Func<db_growth_rate, bool>> where);
db_growth_rate Getdb_growth_rateById(int id);
void Insertdb_growth_rate(db_growth_rate objdb_growth_rate);
void InsertBulkdb_growth_rate(IEnumerable<db_growth_rate> objdb_growth_rate);
void Updatedb_growth_rate(db_growth_rate objdb_growth_rate);
void Deletedb_growth_rate(db_growth_rate objdb_growth_rate);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
