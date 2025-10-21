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
public interface ItblCG_TrainingService : IDisposable
{
 IEnumerable<tblCG_Training> GettblCG_Trainings();
IQueryable<tblCG_Training> GettblCG_Trainings(Expression<Func<tblCG_Training, bool>> where);
tblCG_Training GettblCG_TrainingById(int id);
void InserttblCG_Training(tblCG_Training objtblCG_Training);
void InsertBulktblCG_Training(IEnumerable<tblCG_Training> objtblCG_Training);
void UpdatetblCG_Training(tblCG_Training objtblCG_Training);
void DeletetblCG_Training(tblCG_Training objtblCG_Training);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
