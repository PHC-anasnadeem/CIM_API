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
public interface ItblMobileUser_District_TESTService : IDisposable
{
 IEnumerable<tblMobileUser_District_TEST> GettblMobileUser_District_TESTs();
IQueryable<tblMobileUser_District_TEST> GettblMobileUser_District_TESTs(Expression<Func<tblMobileUser_District_TEST, bool>> where);
tblMobileUser_District_TEST GettblMobileUser_District_TESTById(int id);
void InserttblMobileUser_District_TEST(tblMobileUser_District_TEST objtblMobileUser_District_TEST);
void InsertBulktblMobileUser_District_TEST(IEnumerable<tblMobileUser_District_TEST> objtblMobileUser_District_TEST);
void UpdatetblMobileUser_District_TEST(tblMobileUser_District_TEST objtblMobileUser_District_TEST);
void DeletetblMobileUser_District_TEST(tblMobileUser_District_TEST objtblMobileUser_District_TEST);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
