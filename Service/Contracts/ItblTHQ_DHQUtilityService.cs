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
public interface ItblTHQ_DHQUtilityService : IDisposable
{
 IEnumerable<tblTHQ_DHQUtility> GettblTHQ_DHQUtilitys();
IQueryable<tblTHQ_DHQUtility> GettblTHQ_DHQUtilitys(Expression<Func<tblTHQ_DHQUtility, bool>> where);
tblTHQ_DHQUtility GettblTHQ_DHQUtilityById(int id);
void InserttblTHQ_DHQUtility(tblTHQ_DHQUtility objtblTHQ_DHQUtility);
void InsertBulktblTHQ_DHQUtility(IEnumerable<tblTHQ_DHQUtility> objtblTHQ_DHQUtility);
void UpdatetblTHQ_DHQUtility(tblTHQ_DHQUtility objtblTHQ_DHQUtility);
void DeletetblTHQ_DHQUtility(tblTHQ_DHQUtility objtblTHQ_DHQUtility);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
