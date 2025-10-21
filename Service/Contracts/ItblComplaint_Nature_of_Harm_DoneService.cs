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
public interface ItblComplaint_Nature_of_Harm_DoneService : IDisposable
{
 IEnumerable<tblComplaint_Nature_of_Harm_Done> GettblComplaint_Nature_of_Harm_Dones();
IQueryable<tblComplaint_Nature_of_Harm_Done> GettblComplaint_Nature_of_Harm_Dones(Expression<Func<tblComplaint_Nature_of_Harm_Done, bool>> where);
tblComplaint_Nature_of_Harm_Done GettblComplaint_Nature_of_Harm_DoneById(int id);
void InserttblComplaint_Nature_of_Harm_Done(tblComplaint_Nature_of_Harm_Done objtblComplaint_Nature_of_Harm_Done);
void InsertBulktblComplaint_Nature_of_Harm_Done(IEnumerable<tblComplaint_Nature_of_Harm_Done> objtblComplaint_Nature_of_Harm_Done);
void UpdatetblComplaint_Nature_of_Harm_Done(tblComplaint_Nature_of_Harm_Done objtblComplaint_Nature_of_Harm_Done);
void DeletetblComplaint_Nature_of_Harm_Done(tblComplaint_Nature_of_Harm_Done objtblComplaint_Nature_of_Harm_Done);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
