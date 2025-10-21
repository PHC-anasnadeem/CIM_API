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
public interface ItblBHUUtilityService : IDisposable
{
 IEnumerable<tblBHUUtility> GettblBHUUtilitys();
IQueryable<tblBHUUtility> GettblBHUUtilitys(Expression<Func<tblBHUUtility, bool>> where);
tblBHUUtility GettblBHUUtilityById(int id);
void InserttblBHUUtility(tblBHUUtility objtblBHUUtility);
void InsertBulktblBHUUtility(IEnumerable<tblBHUUtility> objtblBHUUtility);
void UpdatetblBHUUtility(tblBHUUtility objtblBHUUtility);
void DeletetblBHUUtility(tblBHUUtility objtblBHUUtility);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
