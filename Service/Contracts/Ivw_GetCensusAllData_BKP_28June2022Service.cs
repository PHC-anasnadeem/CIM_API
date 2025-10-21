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
public interface Ivw_GetCensusAllData_BKP_28June2022Service : IDisposable
{
 IEnumerable<vw_GetCensusAllData_BKP_28June2022> Getvw_GetCensusAllData_BKP_28June2022s();
IQueryable<vw_GetCensusAllData_BKP_28June2022> Getvw_GetCensusAllData_BKP_28June2022s(Expression<Func<vw_GetCensusAllData_BKP_28June2022, bool>> where);
vw_GetCensusAllData_BKP_28June2022 Getvw_GetCensusAllData_BKP_28June2022ById(int id);
void Insertvw_GetCensusAllData_BKP_28June2022(vw_GetCensusAllData_BKP_28June2022 objvw_GetCensusAllData_BKP_28June2022);
void InsertBulkvw_GetCensusAllData_BKP_28June2022(IEnumerable<vw_GetCensusAllData_BKP_28June2022> objvw_GetCensusAllData_BKP_28June2022);
void Updatevw_GetCensusAllData_BKP_28June2022(vw_GetCensusAllData_BKP_28June2022 objvw_GetCensusAllData_BKP_28June2022);
void Deletevw_GetCensusAllData_BKP_28June2022(vw_GetCensusAllData_BKP_28June2022 objvw_GetCensusAllData_BKP_28June2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
