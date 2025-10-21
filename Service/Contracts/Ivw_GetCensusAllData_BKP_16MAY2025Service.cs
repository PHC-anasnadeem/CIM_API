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
public interface Ivw_GetCensusAllData_BKP_16MAY2025Service : IDisposable
{
 IEnumerable<vw_GetCensusAllData_BKP_16MAY2025> Getvw_GetCensusAllData_BKP_16MAY2025s();
IQueryable<vw_GetCensusAllData_BKP_16MAY2025> Getvw_GetCensusAllData_BKP_16MAY2025s(Expression<Func<vw_GetCensusAllData_BKP_16MAY2025, bool>> where);
vw_GetCensusAllData_BKP_16MAY2025 Getvw_GetCensusAllData_BKP_16MAY2025ById(int id);
void Insertvw_GetCensusAllData_BKP_16MAY2025(vw_GetCensusAllData_BKP_16MAY2025 objvw_GetCensusAllData_BKP_16MAY2025);
void InsertBulkvw_GetCensusAllData_BKP_16MAY2025(IEnumerable<vw_GetCensusAllData_BKP_16MAY2025> objvw_GetCensusAllData_BKP_16MAY2025);
void Updatevw_GetCensusAllData_BKP_16MAY2025(vw_GetCensusAllData_BKP_16MAY2025 objvw_GetCensusAllData_BKP_16MAY2025);
void Deletevw_GetCensusAllData_BKP_16MAY2025(vw_GetCensusAllData_BKP_16MAY2025 objvw_GetCensusAllData_BKP_16MAY2025);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
