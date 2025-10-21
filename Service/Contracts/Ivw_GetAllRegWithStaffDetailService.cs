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
public interface Ivw_GetAllRegWithStaffDetailService : IDisposable
{
 IEnumerable<vw_GetAllRegWithStaffDetail> Getvw_GetAllRegWithStaffDetails();
IQueryable<vw_GetAllRegWithStaffDetail> Getvw_GetAllRegWithStaffDetails(Expression<Func<vw_GetAllRegWithStaffDetail, bool>> where);
vw_GetAllRegWithStaffDetail Getvw_GetAllRegWithStaffDetailById(int id);
void Insertvw_GetAllRegWithStaffDetail(vw_GetAllRegWithStaffDetail objvw_GetAllRegWithStaffDetail);
void InsertBulkvw_GetAllRegWithStaffDetail(IEnumerable<vw_GetAllRegWithStaffDetail> objvw_GetAllRegWithStaffDetail);
void Updatevw_GetAllRegWithStaffDetail(vw_GetAllRegWithStaffDetail objvw_GetAllRegWithStaffDetail);
void Deletevw_GetAllRegWithStaffDetail(vw_GetAllRegWithStaffDetail objvw_GetAllRegWithStaffDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
