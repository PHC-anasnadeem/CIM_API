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
public interface ItblMobileUsers_BKP_29May2024Service : IDisposable
{
 IEnumerable<tblMobileUsers_BKP_29May2024> GettblMobileUsers_BKP_29May2024s();
IQueryable<tblMobileUsers_BKP_29May2024> GettblMobileUsers_BKP_29May2024s(Expression<Func<tblMobileUsers_BKP_29May2024, bool>> where);
tblMobileUsers_BKP_29May2024 GettblMobileUsers_BKP_29May2024ById(int id);
void InserttblMobileUsers_BKP_29May2024(tblMobileUsers_BKP_29May2024 objtblMobileUsers_BKP_29May2024);
void InsertBulktblMobileUsers_BKP_29May2024(IEnumerable<tblMobileUsers_BKP_29May2024> objtblMobileUsers_BKP_29May2024);
void UpdatetblMobileUsers_BKP_29May2024(tblMobileUsers_BKP_29May2024 objtblMobileUsers_BKP_29May2024);
void DeletetblMobileUsers_BKP_29May2024(tblMobileUsers_BKP_29May2024 objtblMobileUsers_BKP_29May2024);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
