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
public interface Ivw_WeeklyHearingSchedulingService : IDisposable
{
 IEnumerable<vw_WeeklyHearingScheduling> Getvw_WeeklyHearingSchedulings();
IQueryable<vw_WeeklyHearingScheduling> Getvw_WeeklyHearingSchedulings(Expression<Func<vw_WeeklyHearingScheduling, bool>> where);
vw_WeeklyHearingScheduling Getvw_WeeklyHearingSchedulingById(int id);
void Insertvw_WeeklyHearingScheduling(vw_WeeklyHearingScheduling objvw_WeeklyHearingScheduling);
void InsertBulkvw_WeeklyHearingScheduling(IEnumerable<vw_WeeklyHearingScheduling> objvw_WeeklyHearingScheduling);
void Updatevw_WeeklyHearingScheduling(vw_WeeklyHearingScheduling objvw_WeeklyHearingScheduling);
void Deletevw_WeeklyHearingScheduling(vw_WeeklyHearingScheduling objvw_WeeklyHearingScheduling);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
