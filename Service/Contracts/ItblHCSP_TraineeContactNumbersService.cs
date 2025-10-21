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
public interface ItblHCSP_TraineeContactNumbersService : IDisposable
{
 IEnumerable<tblHCSP_TraineeContactNumbers> GettblHCSP_TraineeContactNumberss();
IQueryable<tblHCSP_TraineeContactNumbers> GettblHCSP_TraineeContactNumberss(Expression<Func<tblHCSP_TraineeContactNumbers, bool>> where);
tblHCSP_TraineeContactNumbers GettblHCSP_TraineeContactNumbersById(int id);
void InserttblHCSP_TraineeContactNumbers(tblHCSP_TraineeContactNumbers objtblHCSP_TraineeContactNumbers);
void InsertBulktblHCSP_TraineeContactNumbers(IEnumerable<tblHCSP_TraineeContactNumbers> objtblHCSP_TraineeContactNumbers);
void UpdatetblHCSP_TraineeContactNumbers(tblHCSP_TraineeContactNumbers objtblHCSP_TraineeContactNumbers);
void DeletetblHCSP_TraineeContactNumbers(tblHCSP_TraineeContactNumbers objtblHCSP_TraineeContactNumbers);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
