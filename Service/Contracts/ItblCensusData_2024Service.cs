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
public interface ItblCensusData_2024Service : IDisposable
{
 IEnumerable<tblCensusData_2024> GettblCensusData_2024s();
IQueryable<tblCensusData_2024> GettblCensusData_2024s(Expression<Func<tblCensusData_2024, bool>> where);
tblCensusData_2024 GettblCensusData_2024ById(int id);
void InserttblCensusData_2024(tblCensusData_2024 objtblCensusData_2024);
void InsertBulktblCensusData_2024(IEnumerable<tblCensusData_2024> objtblCensusData_2024);
void UpdatetblCensusData_2024(tblCensusData_2024 objtblCensusData_2024);
void DeletetblCensusData_2024(tblCensusData_2024 objtblCensusData_2024);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
