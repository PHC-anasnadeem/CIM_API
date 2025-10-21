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
public interface Ivw_GetCensusAllData_BKP_14FEB2024Service : IDisposable
{
 IEnumerable<vw_GetCensusAllData_BKP_14FEB2024> Getvw_GetCensusAllData_BKP_14FEB2024s();
IQueryable<vw_GetCensusAllData_BKP_14FEB2024> Getvw_GetCensusAllData_BKP_14FEB2024s(Expression<Func<vw_GetCensusAllData_BKP_14FEB2024, bool>> where);
vw_GetCensusAllData_BKP_14FEB2024 Getvw_GetCensusAllData_BKP_14FEB2024ById(int id);
void Insertvw_GetCensusAllData_BKP_14FEB2024(vw_GetCensusAllData_BKP_14FEB2024 objvw_GetCensusAllData_BKP_14FEB2024);
void InsertBulkvw_GetCensusAllData_BKP_14FEB2024(IEnumerable<vw_GetCensusAllData_BKP_14FEB2024> objvw_GetCensusAllData_BKP_14FEB2024);
void Updatevw_GetCensusAllData_BKP_14FEB2024(vw_GetCensusAllData_BKP_14FEB2024 objvw_GetCensusAllData_BKP_14FEB2024);
void Deletevw_GetCensusAllData_BKP_14FEB2024(vw_GetCensusAllData_BKP_14FEB2024 objvw_GetCensusAllData_BKP_14FEB2024);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
