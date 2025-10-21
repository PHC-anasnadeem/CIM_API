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
public interface ItblNewsEventService : IDisposable
{
 IEnumerable<tblNewsEvent> GettblNewsEvents();
IQueryable<tblNewsEvent> GettblNewsEvents(Expression<Func<tblNewsEvent, bool>> where);
tblNewsEvent GettblNewsEventById(int id);
void InserttblNewsEvent(tblNewsEvent objtblNewsEvent);
void InsertBulktblNewsEvent(IEnumerable<tblNewsEvent> objtblNewsEvent);
void UpdatetblNewsEvent(tblNewsEvent objtblNewsEvent);
void DeletetblNewsEvent(tblNewsEvent objtblNewsEvent);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
