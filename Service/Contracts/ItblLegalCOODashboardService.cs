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
public interface ItblLegalCOODashboardService : IDisposable
{
 IEnumerable<tblLegalCOODashboard> GettblLegalCOODashboards();
IQueryable<tblLegalCOODashboard> GettblLegalCOODashboards(Expression<Func<tblLegalCOODashboard, bool>> where);
tblLegalCOODashboard GettblLegalCOODashboardById(int id);
void InserttblLegalCOODashboard(tblLegalCOODashboard objtblLegalCOODashboard);
void InsertBulktblLegalCOODashboard(IEnumerable<tblLegalCOODashboard> objtblLegalCOODashboard);
void UpdatetblLegalCOODashboard(tblLegalCOODashboard objtblLegalCOODashboard);
void DeletetblLegalCOODashboard(tblLegalCOODashboard objtblLegalCOODashboard);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
