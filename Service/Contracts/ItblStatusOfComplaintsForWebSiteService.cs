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
public interface ItblStatusOfComplaintsForWebSiteService : IDisposable
{
 IEnumerable<tblStatusOfComplaintsForWebSite> GettblStatusOfComplaintsForWebSites();
IQueryable<tblStatusOfComplaintsForWebSite> GettblStatusOfComplaintsForWebSites(Expression<Func<tblStatusOfComplaintsForWebSite, bool>> where);
tblStatusOfComplaintsForWebSite GettblStatusOfComplaintsForWebSiteById(int id);
void InserttblStatusOfComplaintsForWebSite(tblStatusOfComplaintsForWebSite objtblStatusOfComplaintsForWebSite);
void InsertBulktblStatusOfComplaintsForWebSite(IEnumerable<tblStatusOfComplaintsForWebSite> objtblStatusOfComplaintsForWebSite);
void UpdatetblStatusOfComplaintsForWebSite(tblStatusOfComplaintsForWebSite objtblStatusOfComplaintsForWebSite);
void DeletetblStatusOfComplaintsForWebSite(tblStatusOfComplaintsForWebSite objtblStatusOfComplaintsForWebSite);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
