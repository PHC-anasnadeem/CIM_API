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
public interface ItblMobile_UnRegistered_Cluster_250MService : IDisposable
{
 IEnumerable<tblMobile_UnRegistered_Cluster_250M> GettblMobile_UnRegistered_Cluster_250Ms();
IQueryable<tblMobile_UnRegistered_Cluster_250M> GettblMobile_UnRegistered_Cluster_250Ms(Expression<Func<tblMobile_UnRegistered_Cluster_250M, bool>> where);
tblMobile_UnRegistered_Cluster_250M GettblMobile_UnRegistered_Cluster_250MById(int id);
void InserttblMobile_UnRegistered_Cluster_250M(tblMobile_UnRegistered_Cluster_250M objtblMobile_UnRegistered_Cluster_250M);
void InsertBulktblMobile_UnRegistered_Cluster_250M(IEnumerable<tblMobile_UnRegistered_Cluster_250M> objtblMobile_UnRegistered_Cluster_250M);
void UpdatetblMobile_UnRegistered_Cluster_250M(tblMobile_UnRegistered_Cluster_250M objtblMobile_UnRegistered_Cluster_250M);
void DeletetblMobile_UnRegistered_Cluster_250M(tblMobile_UnRegistered_Cluster_250M objtblMobile_UnRegistered_Cluster_250M);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
