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
public interface ItblUserOrganizationTypeService : IDisposable
{
 IEnumerable<tblUserOrganizationType> GettblUserOrganizationTypes();
IQueryable<tblUserOrganizationType> GettblUserOrganizationTypes(Expression<Func<tblUserOrganizationType, bool>> where);
tblUserOrganizationType GettblUserOrganizationTypeById(int id);
void InserttblUserOrganizationType(tblUserOrganizationType objtblUserOrganizationType);
void InsertBulktblUserOrganizationType(IEnumerable<tblUserOrganizationType> objtblUserOrganizationType);
void UpdatetblUserOrganizationType(tblUserOrganizationType objtblUserOrganizationType);
void DeletetblUserOrganizationType(tblUserOrganizationType objtblUserOrganizationType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
