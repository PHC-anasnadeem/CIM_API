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
public interface ItblMobileUser_DistrictService : IDisposable
{
 IEnumerable<tblMobileUser_District> GettblMobileUser_Districts();
IQueryable<tblMobileUser_District> GettblMobileUser_Districts(Expression<Func<tblMobileUser_District, bool>> where);
tblMobileUser_District GettblMobileUser_DistrictById(int id);
void InserttblMobileUser_District(tblMobileUser_District objtblMobileUser_District);
void InsertBulktblMobileUser_District(IEnumerable<tblMobileUser_District> objtblMobileUser_District);
void UpdatetblMobileUser_District(tblMobileUser_District objtblMobileUser_District);
void DeletetblMobileUser_District(tblMobileUser_District objtblMobileUser_District);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
