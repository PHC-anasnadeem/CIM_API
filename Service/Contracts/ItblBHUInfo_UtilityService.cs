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
public interface ItblBHUInfo_UtilityService : IDisposable
{
 IEnumerable<tblBHUInfo_Utility> GettblBHUInfo_Utilitys();
IQueryable<tblBHUInfo_Utility> GettblBHUInfo_Utilitys(Expression<Func<tblBHUInfo_Utility, bool>> where);
tblBHUInfo_Utility GettblBHUInfo_UtilityById(int id);
void InserttblBHUInfo_Utility(tblBHUInfo_Utility objtblBHUInfo_Utility);
void InsertBulktblBHUInfo_Utility(IEnumerable<tblBHUInfo_Utility> objtblBHUInfo_Utility);
void UpdatetblBHUInfo_Utility(tblBHUInfo_Utility objtblBHUInfo_Utility);
void DeletetblBHUInfo_Utility(tblBHUInfo_Utility objtblBHUInfo_Utility);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
