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
public interface Ivw_GetAllComplaints_BocDecisionService : IDisposable
{
 IEnumerable<vw_GetAllComplaints_BocDecision> Getvw_GetAllComplaints_BocDecisions();
IQueryable<vw_GetAllComplaints_BocDecision> Getvw_GetAllComplaints_BocDecisions(Expression<Func<vw_GetAllComplaints_BocDecision, bool>> where);
vw_GetAllComplaints_BocDecision Getvw_GetAllComplaints_BocDecisionById(int id);
void Insertvw_GetAllComplaints_BocDecision(vw_GetAllComplaints_BocDecision objvw_GetAllComplaints_BocDecision);
void InsertBulkvw_GetAllComplaints_BocDecision(IEnumerable<vw_GetAllComplaints_BocDecision> objvw_GetAllComplaints_BocDecision);
void Updatevw_GetAllComplaints_BocDecision(vw_GetAllComplaints_BocDecision objvw_GetAllComplaints_BocDecision);
void Deletevw_GetAllComplaints_BocDecision(vw_GetAllComplaints_BocDecision objvw_GetAllComplaints_BocDecision);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
