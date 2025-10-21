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
public interface ItblAQCFineCollectionService : IDisposable
{
 IEnumerable<tblAQCFineCollection> GettblAQCFineCollections();
IQueryable<tblAQCFineCollection> GettblAQCFineCollections(Expression<Func<tblAQCFineCollection, bool>> where);
tblAQCFineCollection GettblAQCFineCollectionById(int id);
void InserttblAQCFineCollection(tblAQCFineCollection objtblAQCFineCollection);
void InsertBulktblAQCFineCollection(IEnumerable<tblAQCFineCollection> objtblAQCFineCollection);
void UpdatetblAQCFineCollection(tblAQCFineCollection objtblAQCFineCollection);
void DeletetblAQCFineCollection(tblAQCFineCollection objtblAQCFineCollection);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
