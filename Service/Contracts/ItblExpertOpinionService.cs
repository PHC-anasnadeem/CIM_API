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
public interface ItblExpertOpinionService : IDisposable
{
 IEnumerable<tblExpertOpinion> GettblExpertOpinions();
IQueryable<tblExpertOpinion> GettblExpertOpinions(Expression<Func<tblExpertOpinion, bool>> where);
tblExpertOpinion GettblExpertOpinionById(int id);
void InserttblExpertOpinion(tblExpertOpinion objtblExpertOpinion);
void InsertBulktblExpertOpinion(IEnumerable<tblExpertOpinion> objtblExpertOpinion);
void UpdatetblExpertOpinion(tblExpertOpinion objtblExpertOpinion);
void DeletetblExpertOpinion(tblExpertOpinion objtblExpertOpinion);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
