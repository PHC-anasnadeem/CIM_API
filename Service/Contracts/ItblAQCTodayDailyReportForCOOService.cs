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
public interface ItblAQCTodayDailyReportForCOOService : IDisposable
{
 IEnumerable<tblAQCTodayDailyReportForCOO> GettblAQCTodayDailyReportForCOOs();
IQueryable<tblAQCTodayDailyReportForCOO> GettblAQCTodayDailyReportForCOOs(Expression<Func<tblAQCTodayDailyReportForCOO, bool>> where);
tblAQCTodayDailyReportForCOO GettblAQCTodayDailyReportForCOOById(int id);
void InserttblAQCTodayDailyReportForCOO(tblAQCTodayDailyReportForCOO objtblAQCTodayDailyReportForCOO);
void InsertBulktblAQCTodayDailyReportForCOO(IEnumerable<tblAQCTodayDailyReportForCOO> objtblAQCTodayDailyReportForCOO);
void UpdatetblAQCTodayDailyReportForCOO(tblAQCTodayDailyReportForCOO objtblAQCTodayDailyReportForCOO);
void DeletetblAQCTodayDailyReportForCOO(tblAQCTodayDailyReportForCOO objtblAQCTodayDailyReportForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
