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
public interface ItblOrg_TypeService : IDisposable
{
 IEnumerable<tblOrg_Type> GettblOrg_Types();
IQueryable<tblOrg_Type> GettblOrg_Types(Expression<Func<tblOrg_Type, bool>> where);
tblOrg_Type GettblOrg_TypeById(int id);
void InserttblOrg_Type(tblOrg_Type objtblOrg_Type);
void InsertBulktblOrg_Type(IEnumerable<tblOrg_Type> objtblOrg_Type);
void UpdatetblOrg_Type(tblOrg_Type objtblOrg_Type);
void DeletetblOrg_Type(tblOrg_Type objtblOrg_Type);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
