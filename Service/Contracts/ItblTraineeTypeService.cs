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
public interface ItblTraineeTypeService : IDisposable
{
 IEnumerable<tblTraineeType> GettblTraineeTypes();
IQueryable<tblTraineeType> GettblTraineeTypes(Expression<Func<tblTraineeType, bool>> where);
tblTraineeType GettblTraineeTypeById(int id);
void InserttblTraineeType(tblTraineeType objtblTraineeType);
void InsertBulktblTraineeType(IEnumerable<tblTraineeType> objtblTraineeType);
void UpdatetblTraineeType(tblTraineeType objtblTraineeType);
void DeletetblTraineeType(tblTraineeType objtblTraineeType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
