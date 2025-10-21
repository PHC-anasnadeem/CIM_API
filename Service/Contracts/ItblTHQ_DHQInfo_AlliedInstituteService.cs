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
public interface ItblTHQ_DHQInfo_AlliedInstituteService : IDisposable
{
 IEnumerable<tblTHQ_DHQInfo_AlliedInstitute> GettblTHQ_DHQInfo_AlliedInstitutes();
IQueryable<tblTHQ_DHQInfo_AlliedInstitute> GettblTHQ_DHQInfo_AlliedInstitutes(Expression<Func<tblTHQ_DHQInfo_AlliedInstitute, bool>> where);
tblTHQ_DHQInfo_AlliedInstitute GettblTHQ_DHQInfo_AlliedInstituteById(int id);
void InserttblTHQ_DHQInfo_AlliedInstitute(tblTHQ_DHQInfo_AlliedInstitute objtblTHQ_DHQInfo_AlliedInstitute);
void InsertBulktblTHQ_DHQInfo_AlliedInstitute(IEnumerable<tblTHQ_DHQInfo_AlliedInstitute> objtblTHQ_DHQInfo_AlliedInstitute);
void UpdatetblTHQ_DHQInfo_AlliedInstitute(tblTHQ_DHQInfo_AlliedInstitute objtblTHQ_DHQInfo_AlliedInstitute);
void DeletetblTHQ_DHQInfo_AlliedInstitute(tblTHQ_DHQInfo_AlliedInstitute objtblTHQ_DHQInfo_AlliedInstitute);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
