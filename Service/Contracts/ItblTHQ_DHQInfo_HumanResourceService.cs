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
public interface ItblTHQ_DHQInfo_HumanResourceService : IDisposable
{
 IEnumerable<tblTHQ_DHQInfo_HumanResource> GettblTHQ_DHQInfo_HumanResources();
IQueryable<tblTHQ_DHQInfo_HumanResource> GettblTHQ_DHQInfo_HumanResources(Expression<Func<tblTHQ_DHQInfo_HumanResource, bool>> where);
tblTHQ_DHQInfo_HumanResource GettblTHQ_DHQInfo_HumanResourceById(int id);
void InserttblTHQ_DHQInfo_HumanResource(tblTHQ_DHQInfo_HumanResource objtblTHQ_DHQInfo_HumanResource);
void InsertBulktblTHQ_DHQInfo_HumanResource(IEnumerable<tblTHQ_DHQInfo_HumanResource> objtblTHQ_DHQInfo_HumanResource);
void UpdatetblTHQ_DHQInfo_HumanResource(tblTHQ_DHQInfo_HumanResource objtblTHQ_DHQInfo_HumanResource);
void DeletetblTHQ_DHQInfo_HumanResource(tblTHQ_DHQInfo_HumanResource objtblTHQ_DHQInfo_HumanResource);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
