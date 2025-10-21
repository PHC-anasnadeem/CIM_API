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
public interface ItblWebSiteMarqueeService : IDisposable
{
 IEnumerable<tblWebSiteMarquee> GettblWebSiteMarquees();
IQueryable<tblWebSiteMarquee> GettblWebSiteMarquees(Expression<Func<tblWebSiteMarquee, bool>> where);
tblWebSiteMarquee GettblWebSiteMarqueeById(int id);
void InserttblWebSiteMarquee(tblWebSiteMarquee objtblWebSiteMarquee);
void InsertBulktblWebSiteMarquee(IEnumerable<tblWebSiteMarquee> objtblWebSiteMarquee);
void UpdatetblWebSiteMarquee(tblWebSiteMarquee objtblWebSiteMarquee);
void DeletetblWebSiteMarquee(tblWebSiteMarquee objtblWebSiteMarquee);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
