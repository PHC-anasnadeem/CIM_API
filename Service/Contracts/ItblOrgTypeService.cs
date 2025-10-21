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
public interface ItblOrgTypeService : IDisposable
{
 IEnumerable<tblOrgType> GettblOrgTypes();
IQueryable<tblOrgType> GettblOrgTypes(Expression<Func<tblOrgType, bool>> where);
tblOrgType GettblOrgTypeById(int id);
void InserttblOrgType(tblOrgType objtblOrgType);
void InsertBulktblOrgType(IEnumerable<tblOrgType> objtblOrgType);
void UpdatetblOrgType(tblOrgType objtblOrgType);
void DeletetblOrgType(tblOrgType objtblOrgType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
