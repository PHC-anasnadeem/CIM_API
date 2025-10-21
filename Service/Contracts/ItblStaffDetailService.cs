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
public interface ItblStaffDetailService : IDisposable
{
 IEnumerable<tblStaffDetail> GettblStaffDetails();
IQueryable<tblStaffDetail> GettblStaffDetails(Expression<Func<tblStaffDetail, bool>> where);
tblStaffDetail GettblStaffDetailById(int id);
void InserttblStaffDetail(tblStaffDetail objtblStaffDetail);
void InsertBulktblStaffDetail(IEnumerable<tblStaffDetail> objtblStaffDetail);
void UpdatetblStaffDetail(tblStaffDetail objtblStaffDetail);
void DeletetblStaffDetail(tblStaffDetail objtblStaffDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
