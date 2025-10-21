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
public interface Ivw_GetCensusAllData_NEWService : IDisposable
{
 IEnumerable<vw_GetCensusAllData_NEW> Getvw_GetCensusAllData_NEWs();
IQueryable<vw_GetCensusAllData_NEW> Getvw_GetCensusAllData_NEWs(Expression<Func<vw_GetCensusAllData_NEW, bool>> where);
vw_GetCensusAllData_NEW Getvw_GetCensusAllData_NEWById(int id);
void Insertvw_GetCensusAllData_NEW(vw_GetCensusAllData_NEW objvw_GetCensusAllData_NEW);
void InsertBulkvw_GetCensusAllData_NEW(IEnumerable<vw_GetCensusAllData_NEW> objvw_GetCensusAllData_NEW);
void Updatevw_GetCensusAllData_NEW(vw_GetCensusAllData_NEW objvw_GetCensusAllData_NEW);
void Deletevw_GetCensusAllData_NEW(vw_GetCensusAllData_NEW objvw_GetCensusAllData_NEW);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
