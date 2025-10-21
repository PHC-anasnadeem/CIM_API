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
public interface ItblMobileDistanceService : IDisposable
{
 IEnumerable<tblMobileDistance> GettblMobileDistances();
IQueryable<tblMobileDistance> GettblMobileDistances(Expression<Func<tblMobileDistance, bool>> where);
tblMobileDistance GettblMobileDistanceById(int id);
void InserttblMobileDistance(tblMobileDistance objtblMobileDistance);
void InsertBulktblMobileDistance(IEnumerable<tblMobileDistance> objtblMobileDistance);
void UpdatetblMobileDistance(tblMobileDistance objtblMobileDistance);
void DeletetblMobileDistance(tblMobileDistance objtblMobileDistance);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
