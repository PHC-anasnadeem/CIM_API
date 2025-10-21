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
public interface ItblBOCCouncilorService : IDisposable
{
 IEnumerable<tblBOCCouncilor> GettblBOCCouncilors();
IQueryable<tblBOCCouncilor> GettblBOCCouncilors(Expression<Func<tblBOCCouncilor, bool>> where);
tblBOCCouncilor GettblBOCCouncilorById(int id);
void InserttblBOCCouncilor(tblBOCCouncilor objtblBOCCouncilor);
void InsertBulktblBOCCouncilor(IEnumerable<tblBOCCouncilor> objtblBOCCouncilor);
void UpdatetblBOCCouncilor(tblBOCCouncilor objtblBOCCouncilor);
void DeletetblBOCCouncilor(tblBOCCouncilor objtblBOCCouncilor);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
