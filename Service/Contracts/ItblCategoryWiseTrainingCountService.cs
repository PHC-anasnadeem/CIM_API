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
public interface ItblCategoryWiseTrainingCountService : IDisposable
{
 IEnumerable<tblCategoryWiseTrainingCount> GettblCategoryWiseTrainingCounts();
IQueryable<tblCategoryWiseTrainingCount> GettblCategoryWiseTrainingCounts(Expression<Func<tblCategoryWiseTrainingCount, bool>> where);
tblCategoryWiseTrainingCount GettblCategoryWiseTrainingCountById(int id);
void InserttblCategoryWiseTrainingCount(tblCategoryWiseTrainingCount objtblCategoryWiseTrainingCount);
void InsertBulktblCategoryWiseTrainingCount(IEnumerable<tblCategoryWiseTrainingCount> objtblCategoryWiseTrainingCount);
void UpdatetblCategoryWiseTrainingCount(tblCategoryWiseTrainingCount objtblCategoryWiseTrainingCount);
void DeletetblCategoryWiseTrainingCount(tblCategoryWiseTrainingCount objtblCategoryWiseTrainingCount);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
