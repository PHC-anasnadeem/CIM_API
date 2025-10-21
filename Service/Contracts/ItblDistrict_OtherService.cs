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
public interface ItblDistrict_OtherService : IDisposable
{
 IEnumerable<tblDistrict_Other> GettblDistrict_Others();
IQueryable<tblDistrict_Other> GettblDistrict_Others(Expression<Func<tblDistrict_Other, bool>> where);
tblDistrict_Other GettblDistrict_OtherById(int id);
void InserttblDistrict_Other(tblDistrict_Other objtblDistrict_Other);
void InsertBulktblDistrict_Other(IEnumerable<tblDistrict_Other> objtblDistrict_Other);
void UpdatetblDistrict_Other(tblDistrict_Other objtblDistrict_Other);
void DeletetblDistrict_Other(tblDistrict_Other objtblDistrict_Other);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
