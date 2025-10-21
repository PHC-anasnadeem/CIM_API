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
public interface ItblComplaintScanDocService : IDisposable
{
 IEnumerable<tblComplaintScanDoc> GettblComplaintScanDocs();
IQueryable<tblComplaintScanDoc> GettblComplaintScanDocs(Expression<Func<tblComplaintScanDoc, bool>> where);
tblComplaintScanDoc GettblComplaintScanDocById(int id);
void InserttblComplaintScanDoc(tblComplaintScanDoc objtblComplaintScanDoc);
void InsertBulktblComplaintScanDoc(IEnumerable<tblComplaintScanDoc> objtblComplaintScanDoc);
void UpdatetblComplaintScanDoc(tblComplaintScanDoc objtblComplaintScanDoc);
void DeletetblComplaintScanDoc(tblComplaintScanDoc objtblComplaintScanDoc);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
