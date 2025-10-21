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
public interface Ivw_WeeklyHearingCountService : IDisposable
{
 IEnumerable<vw_WeeklyHearingCount> Getvw_WeeklyHearingCounts();
IQueryable<vw_WeeklyHearingCount> Getvw_WeeklyHearingCounts(Expression<Func<vw_WeeklyHearingCount, bool>> where);
vw_WeeklyHearingCount Getvw_WeeklyHearingCountById(int id);
void Insertvw_WeeklyHearingCount(vw_WeeklyHearingCount objvw_WeeklyHearingCount);
void InsertBulkvw_WeeklyHearingCount(IEnumerable<vw_WeeklyHearingCount> objvw_WeeklyHearingCount);
void Updatevw_WeeklyHearingCount(vw_WeeklyHearingCount objvw_WeeklyHearingCount);
void Deletevw_WeeklyHearingCount(vw_WeeklyHearingCount objvw_WeeklyHearingCount);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
