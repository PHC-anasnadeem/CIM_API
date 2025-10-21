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
public interface ItblQuackDeSealedRequest_WebService : IDisposable
{
 IEnumerable<tblQuackDeSealedRequest_Web> GettblQuackDeSealedRequest_Webs();
IQueryable<tblQuackDeSealedRequest_Web> GettblQuackDeSealedRequest_Webs(Expression<Func<tblQuackDeSealedRequest_Web, bool>> where);
tblQuackDeSealedRequest_Web GettblQuackDeSealedRequest_WebById(int id);
void InserttblQuackDeSealedRequest_Web(tblQuackDeSealedRequest_Web objtblQuackDeSealedRequest_Web);
void InsertBulktblQuackDeSealedRequest_Web(IEnumerable<tblQuackDeSealedRequest_Web> objtblQuackDeSealedRequest_Web);
void UpdatetblQuackDeSealedRequest_Web(tblQuackDeSealedRequest_Web objtblQuackDeSealedRequest_Web);
void DeletetblQuackDeSealedRequest_Web(tblQuackDeSealedRequest_Web objtblQuackDeSealedRequest_Web);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
