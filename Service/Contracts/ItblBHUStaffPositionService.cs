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
public interface ItblBHUStaffPositionService : IDisposable
{
 IEnumerable<tblBHUStaffPosition> GettblBHUStaffPositions();
IQueryable<tblBHUStaffPosition> GettblBHUStaffPositions(Expression<Func<tblBHUStaffPosition, bool>> where);
tblBHUStaffPosition GettblBHUStaffPositionById(int id);
void InserttblBHUStaffPosition(tblBHUStaffPosition objtblBHUStaffPosition);
void InsertBulktblBHUStaffPosition(IEnumerable<tblBHUStaffPosition> objtblBHUStaffPosition);
void UpdatetblBHUStaffPosition(tblBHUStaffPosition objtblBHUStaffPosition);
void DeletetblBHUStaffPosition(tblBHUStaffPosition objtblBHUStaffPosition);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
