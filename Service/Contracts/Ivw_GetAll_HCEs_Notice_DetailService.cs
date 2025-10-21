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
public interface Ivw_GetAll_HCEs_Notice_DetailService : IDisposable
{
 IEnumerable<vw_GetAll_HCEs_Notice_Detail> Getvw_GetAll_HCEs_Notice_Details();
IQueryable<vw_GetAll_HCEs_Notice_Detail> Getvw_GetAll_HCEs_Notice_Details(Expression<Func<vw_GetAll_HCEs_Notice_Detail, bool>> where);
vw_GetAll_HCEs_Notice_Detail Getvw_GetAll_HCEs_Notice_DetailById(int id);
void Insertvw_GetAll_HCEs_Notice_Detail(vw_GetAll_HCEs_Notice_Detail objvw_GetAll_HCEs_Notice_Detail);
void InsertBulkvw_GetAll_HCEs_Notice_Detail(IEnumerable<vw_GetAll_HCEs_Notice_Detail> objvw_GetAll_HCEs_Notice_Detail);
void Updatevw_GetAll_HCEs_Notice_Detail(vw_GetAll_HCEs_Notice_Detail objvw_GetAll_HCEs_Notice_Detail);
void Deletevw_GetAll_HCEs_Notice_Detail(vw_GetAll_HCEs_Notice_Detail objvw_GetAll_HCEs_Notice_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
