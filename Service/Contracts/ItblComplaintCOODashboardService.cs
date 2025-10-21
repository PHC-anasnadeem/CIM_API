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
public interface ItblComplaintCOODashboardService : IDisposable
{
 IEnumerable<tblComplaintCOODashboard> GettblComplaintCOODashboards();
IQueryable<tblComplaintCOODashboard> GettblComplaintCOODashboards(Expression<Func<tblComplaintCOODashboard, bool>> where);
tblComplaintCOODashboard GettblComplaintCOODashboardById(int id);
void InserttblComplaintCOODashboard(tblComplaintCOODashboard objtblComplaintCOODashboard);
void InsertBulktblComplaintCOODashboard(IEnumerable<tblComplaintCOODashboard> objtblComplaintCOODashboard);
void UpdatetblComplaintCOODashboard(tblComplaintCOODashboard objtblComplaintCOODashboard);
void DeletetblComplaintCOODashboard(tblComplaintCOODashboard objtblComplaintCOODashboard);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
