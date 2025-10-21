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
public interface ItblAQCAGGREGATEDFACTS_LOGService : IDisposable
{
 IEnumerable<tblAQCAGGREGATEDFACTS_LOG> GettblAQCAGGREGATEDFACTS_LOGs();
IQueryable<tblAQCAGGREGATEDFACTS_LOG> GettblAQCAGGREGATEDFACTS_LOGs(Expression<Func<tblAQCAGGREGATEDFACTS_LOG, bool>> where);
tblAQCAGGREGATEDFACTS_LOG GettblAQCAGGREGATEDFACTS_LOGById(int id);
void InserttblAQCAGGREGATEDFACTS_LOG(tblAQCAGGREGATEDFACTS_LOG objtblAQCAGGREGATEDFACTS_LOG);
void InsertBulktblAQCAGGREGATEDFACTS_LOG(IEnumerable<tblAQCAGGREGATEDFACTS_LOG> objtblAQCAGGREGATEDFACTS_LOG);
void UpdatetblAQCAGGREGATEDFACTS_LOG(tblAQCAGGREGATEDFACTS_LOG objtblAQCAGGREGATEDFACTS_LOG);
void DeletetblAQCAGGREGATEDFACTS_LOG(tblAQCAGGREGATEDFACTS_LOG objtblAQCAGGREGATEDFACTS_LOG);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
