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
public interface ItblCG_Verified_Code_ListService : IDisposable
{
 IEnumerable<tblCG_Verified_Code_List> GettblCG_Verified_Code_Lists();
IQueryable<tblCG_Verified_Code_List> GettblCG_Verified_Code_Lists(Expression<Func<tblCG_Verified_Code_List, bool>> where);
tblCG_Verified_Code_List GettblCG_Verified_Code_ListById(int id);
void InserttblCG_Verified_Code_List(tblCG_Verified_Code_List objtblCG_Verified_Code_List);
void InsertBulktblCG_Verified_Code_List(IEnumerable<tblCG_Verified_Code_List> objtblCG_Verified_Code_List);
void UpdatetblCG_Verified_Code_List(tblCG_Verified_Code_List objtblCG_Verified_Code_List);
void DeletetblCG_Verified_Code_List(tblCG_Verified_Code_List objtblCG_Verified_Code_List);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
