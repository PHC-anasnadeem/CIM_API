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
public interface ItblLicensingSearchQueryService : IDisposable
{
 IEnumerable<tblLicensingSearchQuery> GettblLicensingSearchQuerys();
IQueryable<tblLicensingSearchQuery> GettblLicensingSearchQuerys(Expression<Func<tblLicensingSearchQuery, bool>> where);
tblLicensingSearchQuery GettblLicensingSearchQueryById(int id);
void InserttblLicensingSearchQuery(tblLicensingSearchQuery objtblLicensingSearchQuery);
void InsertBulktblLicensingSearchQuery(IEnumerable<tblLicensingSearchQuery> objtblLicensingSearchQuery);
void UpdatetblLicensingSearchQuery(tblLicensingSearchQuery objtblLicensingSearchQuery);
void DeletetblLicensingSearchQuery(tblLicensingSearchQuery objtblLicensingSearchQuery);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
