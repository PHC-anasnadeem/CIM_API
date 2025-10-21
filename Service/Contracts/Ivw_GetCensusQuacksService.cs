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
public interface Ivw_GetCensusQuacksService : IDisposable
{
 IEnumerable<vw_GetCensusQuacks> Getvw_GetCensusQuackss();
IQueryable<vw_GetCensusQuacks> Getvw_GetCensusQuackss(Expression<Func<vw_GetCensusQuacks, bool>> where);
vw_GetCensusQuacks Getvw_GetCensusQuacksById(int id);
void Insertvw_GetCensusQuacks(vw_GetCensusQuacks objvw_GetCensusQuacks);
void InsertBulkvw_GetCensusQuacks(IEnumerable<vw_GetCensusQuacks> objvw_GetCensusQuacks);
void Updatevw_GetCensusQuacks(vw_GetCensusQuacks objvw_GetCensusQuacks);
void Deletevw_GetCensusQuacks(vw_GetCensusQuacks objvw_GetCensusQuacks);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
