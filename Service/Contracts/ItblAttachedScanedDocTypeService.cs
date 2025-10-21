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
public interface ItblAttachedScanedDocTypeService : IDisposable
{
 IEnumerable<tblAttachedScanedDocType> GettblAttachedScanedDocTypes();
IQueryable<tblAttachedScanedDocType> GettblAttachedScanedDocTypes(Expression<Func<tblAttachedScanedDocType, bool>> where);
tblAttachedScanedDocType GettblAttachedScanedDocTypeById(int id);
void InserttblAttachedScanedDocType(tblAttachedScanedDocType objtblAttachedScanedDocType);
void InsertBulktblAttachedScanedDocType(IEnumerable<tblAttachedScanedDocType> objtblAttachedScanedDocType);
void UpdatetblAttachedScanedDocType(tblAttachedScanedDocType objtblAttachedScanedDocType);
void DeletetblAttachedScanedDocType(tblAttachedScanedDocType objtblAttachedScanedDocType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
