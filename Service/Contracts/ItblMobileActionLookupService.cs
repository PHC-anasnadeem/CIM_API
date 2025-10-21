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
public interface ItblMobileActionLookupService : IDisposable
{
 IEnumerable<tblMobileActionLookup> GettblMobileActionLookups();
IQueryable<tblMobileActionLookup> GettblMobileActionLookups(Expression<Func<tblMobileActionLookup, bool>> where);
tblMobileActionLookup GettblMobileActionLookupById(int id);
void InserttblMobileActionLookup(tblMobileActionLookup objtblMobileActionLookup);
void InsertBulktblMobileActionLookup(IEnumerable<tblMobileActionLookup> objtblMobileActionLookup);
void UpdatetblMobileActionLookup(tblMobileActionLookup objtblMobileActionLookup);
void DeletetblMobileActionLookup(tblMobileActionLookup objtblMobileActionLookup);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
