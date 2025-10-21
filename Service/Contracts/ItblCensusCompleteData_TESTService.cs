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
public interface ItblCensusCompleteData_TESTService : IDisposable
{
 IEnumerable<tblCensusCompleteData_TEST> GettblCensusCompleteData_TESTs();
IQueryable<tblCensusCompleteData_TEST> GettblCensusCompleteData_TESTs(Expression<Func<tblCensusCompleteData_TEST, bool>> where);
tblCensusCompleteData_TEST GettblCensusCompleteData_TESTById(int id);
void InserttblCensusCompleteData_TEST(tblCensusCompleteData_TEST objtblCensusCompleteData_TEST);
void InsertBulktblCensusCompleteData_TEST(IEnumerable<tblCensusCompleteData_TEST> objtblCensusCompleteData_TEST);
void UpdatetblCensusCompleteData_TEST(tblCensusCompleteData_TEST objtblCensusCompleteData_TEST);
void DeletetblCensusCompleteData_TEST(tblCensusCompleteData_TEST objtblCensusCompleteData_TEST);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
