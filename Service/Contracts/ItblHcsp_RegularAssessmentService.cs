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
public interface ItblHcsp_RegularAssessmentService : IDisposable
{
 IEnumerable<tblHcsp_RegularAssessment> GettblHcsp_RegularAssessments();
IQueryable<tblHcsp_RegularAssessment> GettblHcsp_RegularAssessments(Expression<Func<tblHcsp_RegularAssessment, bool>> where);
tblHcsp_RegularAssessment GettblHcsp_RegularAssessmentById(int id);
void InserttblHcsp_RegularAssessment(tblHcsp_RegularAssessment objtblHcsp_RegularAssessment);
void InsertBulktblHcsp_RegularAssessment(IEnumerable<tblHcsp_RegularAssessment> objtblHcsp_RegularAssessment);
void UpdatetblHcsp_RegularAssessment(tblHcsp_RegularAssessment objtblHcsp_RegularAssessment);
void DeletetblHcsp_RegularAssessment(tblHcsp_RegularAssessment objtblHcsp_RegularAssessment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
