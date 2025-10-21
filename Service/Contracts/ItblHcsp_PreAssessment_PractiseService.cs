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
public interface ItblHcsp_PreAssessment_PractiseService : IDisposable
{
 IEnumerable<tblHcsp_PreAssessment_Practise> GettblHcsp_PreAssessment_Practises();
IQueryable<tblHcsp_PreAssessment_Practise> GettblHcsp_PreAssessment_Practises(Expression<Func<tblHcsp_PreAssessment_Practise, bool>> where);
tblHcsp_PreAssessment_Practise GettblHcsp_PreAssessment_PractiseById(int id);
void InserttblHcsp_PreAssessment_Practise(tblHcsp_PreAssessment_Practise objtblHcsp_PreAssessment_Practise);
void InsertBulktblHcsp_PreAssessment_Practise(IEnumerable<tblHcsp_PreAssessment_Practise> objtblHcsp_PreAssessment_Practise);
void UpdatetblHcsp_PreAssessment_Practise(tblHcsp_PreAssessment_Practise objtblHcsp_PreAssessment_Practise);
void DeletetblHcsp_PreAssessment_Practise(tblHcsp_PreAssessment_Practise objtblHcsp_PreAssessment_Practise);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
