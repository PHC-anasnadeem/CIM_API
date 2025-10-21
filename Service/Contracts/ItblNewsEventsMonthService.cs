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
public interface ItblNewsEventsMonthService : IDisposable
{
 IEnumerable<tblNewsEventsMonth> GettblNewsEventsMonths();
IQueryable<tblNewsEventsMonth> GettblNewsEventsMonths(Expression<Func<tblNewsEventsMonth, bool>> where);
tblNewsEventsMonth GettblNewsEventsMonthById(int id);
void InserttblNewsEventsMonth(tblNewsEventsMonth objtblNewsEventsMonth);
void InsertBulktblNewsEventsMonth(IEnumerable<tblNewsEventsMonth> objtblNewsEventsMonth);
void UpdatetblNewsEventsMonth(tblNewsEventsMonth objtblNewsEventsMonth);
void DeletetblNewsEventsMonth(tblNewsEventsMonth objtblNewsEventsMonth);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
