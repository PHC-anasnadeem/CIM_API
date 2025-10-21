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
public interface Ivw_GetAllUnRegisterDataFromCensusService : IDisposable
{
 IEnumerable<vw_GetAllUnRegisterDataFromCensus> Getvw_GetAllUnRegisterDataFromCensuss();
IQueryable<vw_GetAllUnRegisterDataFromCensus> Getvw_GetAllUnRegisterDataFromCensuss(Expression<Func<vw_GetAllUnRegisterDataFromCensus, bool>> where);
vw_GetAllUnRegisterDataFromCensus Getvw_GetAllUnRegisterDataFromCensusById(int id);
void Insertvw_GetAllUnRegisterDataFromCensus(vw_GetAllUnRegisterDataFromCensus objvw_GetAllUnRegisterDataFromCensus);
void InsertBulkvw_GetAllUnRegisterDataFromCensus(IEnumerable<vw_GetAllUnRegisterDataFromCensus> objvw_GetAllUnRegisterDataFromCensus);
void Updatevw_GetAllUnRegisterDataFromCensus(vw_GetAllUnRegisterDataFromCensus objvw_GetAllUnRegisterDataFromCensus);
void Deletevw_GetAllUnRegisterDataFromCensus(vw_GetAllUnRegisterDataFromCensus objvw_GetAllUnRegisterDataFromCensus);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
