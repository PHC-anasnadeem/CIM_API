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
public interface Ivw_GetAggregatedPlan_TeamWiseCountsService : IDisposable
{
 IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts> Getvw_GetAggregatedPlan_TeamWiseCountss();
IQueryable<vw_GetAggregatedPlan_TeamWiseCounts> Getvw_GetAggregatedPlan_TeamWiseCountss(Expression<Func<vw_GetAggregatedPlan_TeamWiseCounts, bool>> where);
vw_GetAggregatedPlan_TeamWiseCounts Getvw_GetAggregatedPlan_TeamWiseCountsById(int id);
void Insertvw_GetAggregatedPlan_TeamWiseCounts(vw_GetAggregatedPlan_TeamWiseCounts objvw_GetAggregatedPlan_TeamWiseCounts);
void InsertBulkvw_GetAggregatedPlan_TeamWiseCounts(IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts> objvw_GetAggregatedPlan_TeamWiseCounts);
void Updatevw_GetAggregatedPlan_TeamWiseCounts(vw_GetAggregatedPlan_TeamWiseCounts objvw_GetAggregatedPlan_TeamWiseCounts);
void Deletevw_GetAggregatedPlan_TeamWiseCounts(vw_GetAggregatedPlan_TeamWiseCounts objvw_GetAggregatedPlan_TeamWiseCounts);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
