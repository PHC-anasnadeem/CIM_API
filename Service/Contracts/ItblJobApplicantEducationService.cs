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
public interface ItblJobApplicantEducationService : IDisposable
{
 IEnumerable<tblJobApplicantEducation> GettblJobApplicantEducations();
IQueryable<tblJobApplicantEducation> GettblJobApplicantEducations(Expression<Func<tblJobApplicantEducation, bool>> where);
tblJobApplicantEducation GettblJobApplicantEducationById(int id);
void InserttblJobApplicantEducation(tblJobApplicantEducation objtblJobApplicantEducation);
void InsertBulktblJobApplicantEducation(IEnumerable<tblJobApplicantEducation> objtblJobApplicantEducation);
void UpdatetblJobApplicantEducation(tblJobApplicantEducation objtblJobApplicantEducation);
void DeletetblJobApplicantEducation(tblJobApplicantEducation objtblJobApplicantEducation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
