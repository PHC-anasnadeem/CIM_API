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
public interface ItblHcsp_PreAssessmentService : IDisposable
{
 IEnumerable<tblHcsp_PreAssessment> GettblHcsp_PreAssessments();
IQueryable<tblHcsp_PreAssessment> GettblHcsp_PreAssessments(Expression<Func<tblHcsp_PreAssessment, bool>> where);
tblHcsp_PreAssessment GettblHcsp_PreAssessmentById(int id);
void InserttblHcsp_PreAssessment(tblHcsp_PreAssessment objtblHcsp_PreAssessment);
void InsertBulktblHcsp_PreAssessment(IEnumerable<tblHcsp_PreAssessment> objtblHcsp_PreAssessment);
void UpdatetblHcsp_PreAssessment(tblHcsp_PreAssessment objtblHcsp_PreAssessment);
void DeletetblHcsp_PreAssessment(tblHcsp_PreAssessment objtblHcsp_PreAssessment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
