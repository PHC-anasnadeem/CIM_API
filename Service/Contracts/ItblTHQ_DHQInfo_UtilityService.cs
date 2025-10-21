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
public interface ItblTHQ_DHQInfo_UtilityService : IDisposable
{
 IEnumerable<tblTHQ_DHQInfo_Utility> GettblTHQ_DHQInfo_Utilitys();
IQueryable<tblTHQ_DHQInfo_Utility> GettblTHQ_DHQInfo_Utilitys(Expression<Func<tblTHQ_DHQInfo_Utility, bool>> where);
tblTHQ_DHQInfo_Utility GettblTHQ_DHQInfo_UtilityById(int id);
void InserttblTHQ_DHQInfo_Utility(tblTHQ_DHQInfo_Utility objtblTHQ_DHQInfo_Utility);
void InsertBulktblTHQ_DHQInfo_Utility(IEnumerable<tblTHQ_DHQInfo_Utility> objtblTHQ_DHQInfo_Utility);
void UpdatetblTHQ_DHQInfo_Utility(tblTHQ_DHQInfo_Utility objtblTHQ_DHQInfo_Utility);
void DeletetblTHQ_DHQInfo_Utility(tblTHQ_DHQInfo_Utility objtblTHQ_DHQInfo_Utility);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
