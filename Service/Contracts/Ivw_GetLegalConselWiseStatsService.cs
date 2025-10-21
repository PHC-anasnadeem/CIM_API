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
public interface Ivw_GetLegalConselWiseStatsService : IDisposable
{
 IEnumerable<vw_GetLegalConselWiseStats> Getvw_GetLegalConselWiseStatss();
IQueryable<vw_GetLegalConselWiseStats> Getvw_GetLegalConselWiseStatss(Expression<Func<vw_GetLegalConselWiseStats, bool>> where);
vw_GetLegalConselWiseStats Getvw_GetLegalConselWiseStatsById(int id);
void Insertvw_GetLegalConselWiseStats(vw_GetLegalConselWiseStats objvw_GetLegalConselWiseStats);
void InsertBulkvw_GetLegalConselWiseStats(IEnumerable<vw_GetLegalConselWiseStats> objvw_GetLegalConselWiseStats);
void Updatevw_GetLegalConselWiseStats(vw_GetLegalConselWiseStats objvw_GetLegalConselWiseStats);
void Deletevw_GetLegalConselWiseStats(vw_GetLegalConselWiseStats objvw_GetLegalConselWiseStats);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
