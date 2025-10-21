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
public interface ItblMenuService : IDisposable
{
 IEnumerable<tblMenu> GettblMenus();
IQueryable<tblMenu> GettblMenus(Expression<Func<tblMenu, bool>> where);
tblMenu GettblMenuById(int id);
void InserttblMenu(tblMenu objtblMenu);
void InsertBulktblMenu(IEnumerable<tblMenu> objtblMenu);
void UpdatetblMenu(tblMenu objtblMenu);
void DeletetblMenu(tblMenu objtblMenu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
