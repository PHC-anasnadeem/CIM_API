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
public interface ItblMobileUserRoleService : IDisposable
{
 IEnumerable<tblMobileUserRole> GettblMobileUserRoles();
IQueryable<tblMobileUserRole> GettblMobileUserRoles(Expression<Func<tblMobileUserRole, bool>> where);
tblMobileUserRole GettblMobileUserRoleById(int id);
void InserttblMobileUserRole(tblMobileUserRole objtblMobileUserRole);
void InsertBulktblMobileUserRole(IEnumerable<tblMobileUserRole> objtblMobileUserRole);
void UpdatetblMobileUserRole(tblMobileUserRole objtblMobileUserRole);
void DeletetblMobileUserRole(tblMobileUserRole objtblMobileUserRole);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
