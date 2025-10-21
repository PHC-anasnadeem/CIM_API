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
public interface ItblBHUStaffResidenceStatuService : IDisposable
{
 IEnumerable<tblBHUStaffResidenceStatu> GettblBHUStaffResidenceStatus();
IQueryable<tblBHUStaffResidenceStatu> GettblBHUStaffResidenceStatus(Expression<Func<tblBHUStaffResidenceStatu, bool>> where);
tblBHUStaffResidenceStatu GettblBHUStaffResidenceStatuById(int id);
void InserttblBHUStaffResidenceStatu(tblBHUStaffResidenceStatu objtblBHUStaffResidenceStatu);
void InsertBulktblBHUStaffResidenceStatu(IEnumerable<tblBHUStaffResidenceStatu> objtblBHUStaffResidenceStatu);
void UpdatetblBHUStaffResidenceStatu(tblBHUStaffResidenceStatu objtblBHUStaffResidenceStatu);
void DeletetblBHUStaffResidenceStatu(tblBHUStaffResidenceStatu objtblBHUStaffResidenceStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
