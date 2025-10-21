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
public interface ItblTrainingForWebSiteService : IDisposable
{
 IEnumerable<tblTrainingForWebSite> GettblTrainingForWebSites();
IQueryable<tblTrainingForWebSite> GettblTrainingForWebSites(Expression<Func<tblTrainingForWebSite, bool>> where);
tblTrainingForWebSite GettblTrainingForWebSiteById(int id);
void InserttblTrainingForWebSite(tblTrainingForWebSite objtblTrainingForWebSite);
void InsertBulktblTrainingForWebSite(IEnumerable<tblTrainingForWebSite> objtblTrainingForWebSite);
void UpdatetblTrainingForWebSite(tblTrainingForWebSite objtblTrainingForWebSite);
void DeletetblTrainingForWebSite(tblTrainingForWebSite objtblTrainingForWebSite);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
