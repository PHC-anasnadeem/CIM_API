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
public interface ItblAQCMap_LOGService : IDisposable
{
 IEnumerable<tblAQCMap_LOG> GettblAQCMap_LOGs();
IQueryable<tblAQCMap_LOG> GettblAQCMap_LOGs(Expression<Func<tblAQCMap_LOG, bool>> where);
tblAQCMap_LOG GettblAQCMap_LOGById(int id);
void InserttblAQCMap_LOG(tblAQCMap_LOG objtblAQCMap_LOG);
void InsertBulktblAQCMap_LOG(IEnumerable<tblAQCMap_LOG> objtblAQCMap_LOG);
void UpdatetblAQCMap_LOG(tblAQCMap_LOG objtblAQCMap_LOG);
void DeletetblAQCMap_LOG(tblAQCMap_LOG objtblAQCMap_LOG);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
