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
public interface INewBHUPreAssessment_Service : IDisposable
{
 IEnumerable<NewBHUPreAssessment_> GetNewBHUPreAssessment_s();
IQueryable<NewBHUPreAssessment_> GetNewBHUPreAssessment_s(Expression<Func<NewBHUPreAssessment_, bool>> where);
NewBHUPreAssessment_ GetNewBHUPreAssessment_ById(int id);
void InsertNewBHUPreAssessment_(NewBHUPreAssessment_ objNewBHUPreAssessment_);
void InsertBulkNewBHUPreAssessment_(IEnumerable<NewBHUPreAssessment_> objNewBHUPreAssessment_);
void UpdateNewBHUPreAssessment_(NewBHUPreAssessment_ objNewBHUPreAssessment_);
void DeleteNewBHUPreAssessment_(NewBHUPreAssessment_ objNewBHUPreAssessment_);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
