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
public interface Ivw_GetAllCaseLitigationDetailService : IDisposable
{
 IEnumerable<vw_GetAllCaseLitigationDetail> Getvw_GetAllCaseLitigationDetails();
IQueryable<vw_GetAllCaseLitigationDetail> Getvw_GetAllCaseLitigationDetails(Expression<Func<vw_GetAllCaseLitigationDetail, bool>> where);
vw_GetAllCaseLitigationDetail Getvw_GetAllCaseLitigationDetailById(int id);
void Insertvw_GetAllCaseLitigationDetail(vw_GetAllCaseLitigationDetail objvw_GetAllCaseLitigationDetail);
void InsertBulkvw_GetAllCaseLitigationDetail(IEnumerable<vw_GetAllCaseLitigationDetail> objvw_GetAllCaseLitigationDetail);
void Updatevw_GetAllCaseLitigationDetail(vw_GetAllCaseLitigationDetail objvw_GetAllCaseLitigationDetail);
void Deletevw_GetAllCaseLitigationDetail(vw_GetAllCaseLitigationDetail objvw_GetAllCaseLitigationDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
