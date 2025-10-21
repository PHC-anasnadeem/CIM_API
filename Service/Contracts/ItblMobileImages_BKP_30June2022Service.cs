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
public interface ItblMobileImages_BKP_30June2022Service : IDisposable
{
 IEnumerable<tblMobileImages_BKP_30June2022> GettblMobileImages_BKP_30June2022s();
IQueryable<tblMobileImages_BKP_30June2022> GettblMobileImages_BKP_30June2022s(Expression<Func<tblMobileImages_BKP_30June2022, bool>> where);
tblMobileImages_BKP_30June2022 GettblMobileImages_BKP_30June2022ById(int id);
void InserttblMobileImages_BKP_30June2022(tblMobileImages_BKP_30June2022 objtblMobileImages_BKP_30June2022);
void InsertBulktblMobileImages_BKP_30June2022(IEnumerable<tblMobileImages_BKP_30June2022> objtblMobileImages_BKP_30June2022);
void UpdatetblMobileImages_BKP_30June2022(tblMobileImages_BKP_30June2022 objtblMobileImages_BKP_30June2022);
void DeletetblMobileImages_BKP_30June2022(tblMobileImages_BKP_30June2022 objtblMobileImages_BKP_30June2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
