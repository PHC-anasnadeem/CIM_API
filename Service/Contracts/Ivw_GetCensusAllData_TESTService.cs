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
public interface Ivw_GetCensusAllData_TESTService : IDisposable
{
 IEnumerable<vw_GetCensusAllData_TEST> Getvw_GetCensusAllData_TESTs();
IQueryable<vw_GetCensusAllData_TEST> Getvw_GetCensusAllData_TESTs(Expression<Func<vw_GetCensusAllData_TEST, bool>> where);
vw_GetCensusAllData_TEST Getvw_GetCensusAllData_TESTById(int id);
void Insertvw_GetCensusAllData_TEST(vw_GetCensusAllData_TEST objvw_GetCensusAllData_TEST);
void InsertBulkvw_GetCensusAllData_TEST(IEnumerable<vw_GetCensusAllData_TEST> objvw_GetCensusAllData_TEST);
void Updatevw_GetCensusAllData_TEST(vw_GetCensusAllData_TEST objvw_GetCensusAllData_TEST);
void Deletevw_GetCensusAllData_TEST(vw_GetCensusAllData_TEST objvw_GetCensusAllData_TEST);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
