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
public interface ItblJobApplicantTrainingService : IDisposable
{
 IEnumerable<tblJobApplicantTraining> GettblJobApplicantTrainings();
IQueryable<tblJobApplicantTraining> GettblJobApplicantTrainings(Expression<Func<tblJobApplicantTraining, bool>> where);
tblJobApplicantTraining GettblJobApplicantTrainingById(int id);
void InserttblJobApplicantTraining(tblJobApplicantTraining objtblJobApplicantTraining);
void InsertBulktblJobApplicantTraining(IEnumerable<tblJobApplicantTraining> objtblJobApplicantTraining);
void UpdatetblJobApplicantTraining(tblJobApplicantTraining objtblJobApplicantTraining);
void DeletetblJobApplicantTraining(tblJobApplicantTraining objtblJobApplicantTraining);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
