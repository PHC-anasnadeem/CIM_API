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
public interface ItblMobileImages_BKP_15APR2025Service : IDisposable
{
 IEnumerable<tblMobileImages_BKP_15APR2025> GettblMobileImages_BKP_15APR2025s();
IQueryable<tblMobileImages_BKP_15APR2025> GettblMobileImages_BKP_15APR2025s(Expression<Func<tblMobileImages_BKP_15APR2025, bool>> where);
tblMobileImages_BKP_15APR2025 GettblMobileImages_BKP_15APR2025ById(int id);
void InserttblMobileImages_BKP_15APR2025(tblMobileImages_BKP_15APR2025 objtblMobileImages_BKP_15APR2025);
void InsertBulktblMobileImages_BKP_15APR2025(IEnumerable<tblMobileImages_BKP_15APR2025> objtblMobileImages_BKP_15APR2025);
void UpdatetblMobileImages_BKP_15APR2025(tblMobileImages_BKP_15APR2025 objtblMobileImages_BKP_15APR2025);
void DeletetblMobileImages_BKP_15APR2025(tblMobileImages_BKP_15APR2025 objtblMobileImages_BKP_15APR2025);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
