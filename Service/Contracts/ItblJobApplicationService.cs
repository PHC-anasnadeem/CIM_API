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
public interface ItblJobApplicationService : IDisposable
{
 IEnumerable<tblJobApplication> GettblJobApplications();
IQueryable<tblJobApplication> GettblJobApplications(Expression<Func<tblJobApplication, bool>> where);
tblJobApplication GettblJobApplicationById(int id);
void InserttblJobApplication(tblJobApplication objtblJobApplication);
void InsertBulktblJobApplication(IEnumerable<tblJobApplication> objtblJobApplication);
void UpdatetblJobApplication(tblJobApplication objtblJobApplication);
void DeletetblJobApplication(tblJobApplication objtblJobApplication);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
