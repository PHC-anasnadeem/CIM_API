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
public interface ItblNewsEventsDetailService : IDisposable
{
 IEnumerable<tblNewsEventsDetail> GettblNewsEventsDetails();
IQueryable<tblNewsEventsDetail> GettblNewsEventsDetails(Expression<Func<tblNewsEventsDetail, bool>> where);
tblNewsEventsDetail GettblNewsEventsDetailById(int id);
void InserttblNewsEventsDetail(tblNewsEventsDetail objtblNewsEventsDetail);
void InsertBulktblNewsEventsDetail(IEnumerable<tblNewsEventsDetail> objtblNewsEventsDetail);
void UpdatetblNewsEventsDetail(tblNewsEventsDetail objtblNewsEventsDetail);
void DeletetblNewsEventsDetail(tblNewsEventsDetail objtblNewsEventsDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
