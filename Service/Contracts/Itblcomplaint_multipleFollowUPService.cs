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
public interface Itblcomplaint_multipleFollowUPService : IDisposable
{
 IEnumerable<tblcomplaint_multipleFollowUP> Gettblcomplaint_multipleFollowUPs();
IQueryable<tblcomplaint_multipleFollowUP> Gettblcomplaint_multipleFollowUPs(Expression<Func<tblcomplaint_multipleFollowUP, bool>> where);
tblcomplaint_multipleFollowUP Gettblcomplaint_multipleFollowUPById(int id);
void Inserttblcomplaint_multipleFollowUP(tblcomplaint_multipleFollowUP objtblcomplaint_multipleFollowUP);
void InsertBulktblcomplaint_multipleFollowUP(IEnumerable<tblcomplaint_multipleFollowUP> objtblcomplaint_multipleFollowUP);
void Updatetblcomplaint_multipleFollowUP(tblcomplaint_multipleFollowUP objtblcomplaint_multipleFollowUP);
void Deletetblcomplaint_multipleFollowUP(tblcomplaint_multipleFollowUP objtblcomplaint_multipleFollowUP);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
