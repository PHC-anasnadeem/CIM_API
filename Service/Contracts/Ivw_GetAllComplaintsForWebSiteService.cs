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
public interface Ivw_GetAllComplaintsForWebSiteService : IDisposable
{
 IEnumerable<vw_GetAllComplaintsForWebSite> Getvw_GetAllComplaintsForWebSites();
IQueryable<vw_GetAllComplaintsForWebSite> Getvw_GetAllComplaintsForWebSites(Expression<Func<vw_GetAllComplaintsForWebSite, bool>> where);
vw_GetAllComplaintsForWebSite Getvw_GetAllComplaintsForWebSiteById(int id);
void Insertvw_GetAllComplaintsForWebSite(vw_GetAllComplaintsForWebSite objvw_GetAllComplaintsForWebSite);
void InsertBulkvw_GetAllComplaintsForWebSite(IEnumerable<vw_GetAllComplaintsForWebSite> objvw_GetAllComplaintsForWebSite);
void Updatevw_GetAllComplaintsForWebSite(vw_GetAllComplaintsForWebSite objvw_GetAllComplaintsForWebSite);
void Deletevw_GetAllComplaintsForWebSite(vw_GetAllComplaintsForWebSite objvw_GetAllComplaintsForWebSite);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
