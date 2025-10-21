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
public interface ItblMobileRoleService : IDisposable
{
 IEnumerable<tblMobileRole> GettblMobileRoles();
IQueryable<tblMobileRole> GettblMobileRoles(Expression<Func<tblMobileRole, bool>> where);
tblMobileRole GettblMobileRoleById(int id);
void InserttblMobileRole(tblMobileRole objtblMobileRole);
void InsertBulktblMobileRole(IEnumerable<tblMobileRole> objtblMobileRole);
void UpdatetblMobileRole(tblMobileRole objtblMobileRole);
void DeletetblMobileRole(tblMobileRole objtblMobileRole);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
