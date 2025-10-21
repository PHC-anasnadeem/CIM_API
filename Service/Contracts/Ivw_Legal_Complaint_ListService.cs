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
public interface Ivw_Legal_Complaint_ListService : IDisposable
{
 IEnumerable<vw_Legal_Complaint_List> Getvw_Legal_Complaint_Lists();
IQueryable<vw_Legal_Complaint_List> Getvw_Legal_Complaint_Lists(Expression<Func<vw_Legal_Complaint_List, bool>> where);
vw_Legal_Complaint_List Getvw_Legal_Complaint_ListById(int id);
void Insertvw_Legal_Complaint_List(vw_Legal_Complaint_List objvw_Legal_Complaint_List);
void InsertBulkvw_Legal_Complaint_List(IEnumerable<vw_Legal_Complaint_List> objvw_Legal_Complaint_List);
void Updatevw_Legal_Complaint_List(vw_Legal_Complaint_List objvw_Legal_Complaint_List);
void Deletevw_Legal_Complaint_List(vw_Legal_Complaint_List objvw_Legal_Complaint_List);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
