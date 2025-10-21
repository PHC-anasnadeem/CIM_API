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
public interface Itblcomplaint_multipleHCEService : IDisposable
{
 IEnumerable<tblcomplaint_multipleHCE> Gettblcomplaint_multipleHCEs();
IQueryable<tblcomplaint_multipleHCE> Gettblcomplaint_multipleHCEs(Expression<Func<tblcomplaint_multipleHCE, bool>> where);
tblcomplaint_multipleHCE Gettblcomplaint_multipleHCEById(int id);
void Inserttblcomplaint_multipleHCE(tblcomplaint_multipleHCE objtblcomplaint_multipleHCE);
void InsertBulktblcomplaint_multipleHCE(IEnumerable<tblcomplaint_multipleHCE> objtblcomplaint_multipleHCE);
void Updatetblcomplaint_multipleHCE(tblcomplaint_multipleHCE objtblcomplaint_multipleHCE);
void Deletetblcomplaint_multipleHCE(tblcomplaint_multipleHCE objtblcomplaint_multipleHCE);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
