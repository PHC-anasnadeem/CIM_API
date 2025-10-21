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
public interface ItblTrainingCategoryService : IDisposable
{
 IEnumerable<tblTrainingCategory> GettblTrainingCategorys();
IQueryable<tblTrainingCategory> GettblTrainingCategorys(Expression<Func<tblTrainingCategory, bool>> where);
tblTrainingCategory GettblTrainingCategoryById(int id);
void InserttblTrainingCategory(tblTrainingCategory objtblTrainingCategory);
void InsertBulktblTrainingCategory(IEnumerable<tblTrainingCategory> objtblTrainingCategory);
void UpdatetblTrainingCategory(tblTrainingCategory objtblTrainingCategory);
void DeletetblTrainingCategory(tblTrainingCategory objtblTrainingCategory);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
