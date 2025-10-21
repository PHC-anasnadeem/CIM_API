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
public interface ItblTHQ_DHQHumanResourceService : IDisposable
{
 IEnumerable<tblTHQ_DHQHumanResource> GettblTHQ_DHQHumanResources();
IQueryable<tblTHQ_DHQHumanResource> GettblTHQ_DHQHumanResources(Expression<Func<tblTHQ_DHQHumanResource, bool>> where);
tblTHQ_DHQHumanResource GettblTHQ_DHQHumanResourceById(int id);
void InserttblTHQ_DHQHumanResource(tblTHQ_DHQHumanResource objtblTHQ_DHQHumanResource);
void InsertBulktblTHQ_DHQHumanResource(IEnumerable<tblTHQ_DHQHumanResource> objtblTHQ_DHQHumanResource);
void UpdatetblTHQ_DHQHumanResource(tblTHQ_DHQHumanResource objtblTHQ_DHQHumanResource);
void DeletetblTHQ_DHQHumanResource(tblTHQ_DHQHumanResource objtblTHQ_DHQHumanResource);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
