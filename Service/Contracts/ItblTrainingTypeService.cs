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
public interface ItblTrainingTypeService : IDisposable
{
 IEnumerable<tblTrainingType> GettblTrainingTypes();
IQueryable<tblTrainingType> GettblTrainingTypes(Expression<Func<tblTrainingType, bool>> where);
tblTrainingType GettblTrainingTypeById(int id);
void InserttblTrainingType(tblTrainingType objtblTrainingType);
void InsertBulktblTrainingType(IEnumerable<tblTrainingType> objtblTrainingType);
void UpdatetblTrainingType(tblTrainingType objtblTrainingType);
void DeletetblTrainingType(tblTrainingType objtblTrainingType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
