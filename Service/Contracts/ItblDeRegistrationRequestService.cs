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
public interface ItblDeRegistrationRequestService : IDisposable
{
 IEnumerable<tblDeRegistrationRequest> GettblDeRegistrationRequests();
IQueryable<tblDeRegistrationRequest> GettblDeRegistrationRequests(Expression<Func<tblDeRegistrationRequest, bool>> where);
tblDeRegistrationRequest GettblDeRegistrationRequestById(int id);
void InserttblDeRegistrationRequest(tblDeRegistrationRequest objtblDeRegistrationRequest);
void InsertBulktblDeRegistrationRequest(IEnumerable<tblDeRegistrationRequest> objtblDeRegistrationRequest);
void UpdatetblDeRegistrationRequest(tblDeRegistrationRequest objtblDeRegistrationRequest);
void DeletetblDeRegistrationRequest(tblDeRegistrationRequest objtblDeRegistrationRequest);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
