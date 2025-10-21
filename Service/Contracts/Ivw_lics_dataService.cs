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
public interface Ivw_lics_dataService : IDisposable
{
 IEnumerable<vw_lics_data> Getvw_lics_datas();
IQueryable<vw_lics_data> Getvw_lics_datas(Expression<Func<vw_lics_data, bool>> where);
vw_lics_data Getvw_lics_dataById(int id);
void Insertvw_lics_data(vw_lics_data objvw_lics_data);
void InsertBulkvw_lics_data(IEnumerable<vw_lics_data> objvw_lics_data);
void Updatevw_lics_data(vw_lics_data objvw_lics_data);
void Deletevw_lics_data(vw_lics_data objvw_lics_data);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
