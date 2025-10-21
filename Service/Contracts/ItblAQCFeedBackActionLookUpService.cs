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
public interface ItblAQCFeedBackActionLookUpService : IDisposable
{
 IEnumerable<tblAQCFeedBackActionLookUp> GettblAQCFeedBackActionLookUps();
IQueryable<tblAQCFeedBackActionLookUp> GettblAQCFeedBackActionLookUps(Expression<Func<tblAQCFeedBackActionLookUp, bool>> where);
tblAQCFeedBackActionLookUp GettblAQCFeedBackActionLookUpById(int id);
void InserttblAQCFeedBackActionLookUp(tblAQCFeedBackActionLookUp objtblAQCFeedBackActionLookUp);
void InsertBulktblAQCFeedBackActionLookUp(IEnumerable<tblAQCFeedBackActionLookUp> objtblAQCFeedBackActionLookUp);
void UpdatetblAQCFeedBackActionLookUp(tblAQCFeedBackActionLookUp objtblAQCFeedBackActionLookUp);
void DeletetblAQCFeedBackActionLookUp(tblAQCFeedBackActionLookUp objtblAQCFeedBackActionLookUp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
