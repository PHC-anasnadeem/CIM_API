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
public interface ItblHcsp_TrainingService : IDisposable
{
 IEnumerable<tblHcsp_Training> GettblHcsp_Trainings();
IQueryable<tblHcsp_Training> GettblHcsp_Trainings(Expression<Func<tblHcsp_Training, bool>> where);
tblHcsp_Training GettblHcsp_TrainingById(int id);
void InserttblHcsp_Training(tblHcsp_Training objtblHcsp_Training);
void InsertBulktblHcsp_Training(IEnumerable<tblHcsp_Training> objtblHcsp_Training);
void UpdatetblHcsp_Training(tblHcsp_Training objtblHcsp_Training);
void DeletetblHcsp_Training(tblHcsp_Training objtblHcsp_Training);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
