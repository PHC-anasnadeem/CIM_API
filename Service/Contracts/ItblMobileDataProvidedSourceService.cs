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
public interface ItblMobileDataProvidedSourceService : IDisposable
{
 IEnumerable<tblMobileDataProvidedSource> GettblMobileDataProvidedSources();
IQueryable<tblMobileDataProvidedSource> GettblMobileDataProvidedSources(Expression<Func<tblMobileDataProvidedSource, bool>> where);
tblMobileDataProvidedSource GettblMobileDataProvidedSourceById(int id);
void InserttblMobileDataProvidedSource(tblMobileDataProvidedSource objtblMobileDataProvidedSource);
void InsertBulktblMobileDataProvidedSource(IEnumerable<tblMobileDataProvidedSource> objtblMobileDataProvidedSource);
void UpdatetblMobileDataProvidedSource(tblMobileDataProvidedSource objtblMobileDataProvidedSource);
void DeletetblMobileDataProvidedSource(tblMobileDataProvidedSource objtblMobileDataProvidedSource);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
