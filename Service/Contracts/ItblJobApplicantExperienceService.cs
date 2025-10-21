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
public interface ItblJobApplicantExperienceService : IDisposable
{
 IEnumerable<tblJobApplicantExperience> GettblJobApplicantExperiences();
IQueryable<tblJobApplicantExperience> GettblJobApplicantExperiences(Expression<Func<tblJobApplicantExperience, bool>> where);
tblJobApplicantExperience GettblJobApplicantExperienceById(int id);
void InserttblJobApplicantExperience(tblJobApplicantExperience objtblJobApplicantExperience);
void InsertBulktblJobApplicantExperience(IEnumerable<tblJobApplicantExperience> objtblJobApplicantExperience);
void UpdatetblJobApplicantExperience(tblJobApplicantExperience objtblJobApplicantExperience);
void DeletetblJobApplicantExperience(tblJobApplicantExperience objtblJobApplicantExperience);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
