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
public interface ITBL_GetCensusAllData_TESTService : IDisposable
{
 IEnumerable<TBL_GetCensusAllData_TEST> GetTBL_GetCensusAllData_TESTs();
IQueryable<TBL_GetCensusAllData_TEST> GetTBL_GetCensusAllData_TESTs(Expression<Func<TBL_GetCensusAllData_TEST, bool>> where);
TBL_GetCensusAllData_TEST GetTBL_GetCensusAllData_TESTById(int id);
void InsertTBL_GetCensusAllData_TEST(TBL_GetCensusAllData_TEST objTBL_GetCensusAllData_TEST);
void InsertBulkTBL_GetCensusAllData_TEST(IEnumerable<TBL_GetCensusAllData_TEST> objTBL_GetCensusAllData_TEST);
void UpdateTBL_GetCensusAllData_TEST(TBL_GetCensusAllData_TEST objTBL_GetCensusAllData_TEST);
void DeleteTBL_GetCensusAllData_TEST(TBL_GetCensusAllData_TEST objTBL_GetCensusAllData_TEST);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
