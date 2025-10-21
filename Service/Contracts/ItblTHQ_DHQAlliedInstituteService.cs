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
public interface ItblTHQ_DHQAlliedInstituteService : IDisposable
{
 IEnumerable<tblTHQ_DHQAlliedInstitute> GettblTHQ_DHQAlliedInstitutes();
IQueryable<tblTHQ_DHQAlliedInstitute> GettblTHQ_DHQAlliedInstitutes(Expression<Func<tblTHQ_DHQAlliedInstitute, bool>> where);
tblTHQ_DHQAlliedInstitute GettblTHQ_DHQAlliedInstituteById(int id);
void InserttblTHQ_DHQAlliedInstitute(tblTHQ_DHQAlliedInstitute objtblTHQ_DHQAlliedInstitute);
void InsertBulktblTHQ_DHQAlliedInstitute(IEnumerable<tblTHQ_DHQAlliedInstitute> objtblTHQ_DHQAlliedInstitute);
void UpdatetblTHQ_DHQAlliedInstitute(tblTHQ_DHQAlliedInstitute objtblTHQ_DHQAlliedInstitute);
void DeletetblTHQ_DHQAlliedInstitute(tblTHQ_DHQAlliedInstitute objtblTHQ_DHQAlliedInstitute);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
