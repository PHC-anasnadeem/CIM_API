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
public interface Ivw_GetAllComplaintsService : IDisposable
{
 IEnumerable<vw_GetAllComplaints> Getvw_GetAllComplaintss();
IQueryable<vw_GetAllComplaints> Getvw_GetAllComplaintss(Expression<Func<vw_GetAllComplaints, bool>> where);
vw_GetAllComplaints Getvw_GetAllComplaintsById(int id);
void Insertvw_GetAllComplaints(vw_GetAllComplaints objvw_GetAllComplaints);
void InsertBulkvw_GetAllComplaints(IEnumerable<vw_GetAllComplaints> objvw_GetAllComplaints);
void Updatevw_GetAllComplaints(vw_GetAllComplaints objvw_GetAllComplaints);
void Deletevw_GetAllComplaints(vw_GetAllComplaints objvw_GetAllComplaints);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
