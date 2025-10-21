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
public interface ItblMobileCatTypeCountForCOOService : IDisposable
{
 IEnumerable<tblMobileCatTypeCountForCOO> GettblMobileCatTypeCountForCOOs();
IQueryable<tblMobileCatTypeCountForCOO> GettblMobileCatTypeCountForCOOs(Expression<Func<tblMobileCatTypeCountForCOO, bool>> where);
tblMobileCatTypeCountForCOO GettblMobileCatTypeCountForCOOById(int id);
void InserttblMobileCatTypeCountForCOO(tblMobileCatTypeCountForCOO objtblMobileCatTypeCountForCOO);
void InsertBulktblMobileCatTypeCountForCOO(IEnumerable<tblMobileCatTypeCountForCOO> objtblMobileCatTypeCountForCOO);
void UpdatetblMobileCatTypeCountForCOO(tblMobileCatTypeCountForCOO objtblMobileCatTypeCountForCOO);
void DeletetblMobileCatTypeCountForCOO(tblMobileCatTypeCountForCOO objtblMobileCatTypeCountForCOO);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
