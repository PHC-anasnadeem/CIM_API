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
public interface ItblMobile_Quack_Cluster_half_KMService : IDisposable
{
 IEnumerable<tblMobile_Quack_Cluster_half_KM> GettblMobile_Quack_Cluster_half_KMs();
IQueryable<tblMobile_Quack_Cluster_half_KM> GettblMobile_Quack_Cluster_half_KMs(Expression<Func<tblMobile_Quack_Cluster_half_KM, bool>> where);
tblMobile_Quack_Cluster_half_KM GettblMobile_Quack_Cluster_half_KMById(int id);
void InserttblMobile_Quack_Cluster_half_KM(tblMobile_Quack_Cluster_half_KM objtblMobile_Quack_Cluster_half_KM);
void InsertBulktblMobile_Quack_Cluster_half_KM(IEnumerable<tblMobile_Quack_Cluster_half_KM> objtblMobile_Quack_Cluster_half_KM);
void UpdatetblMobile_Quack_Cluster_half_KM(tblMobile_Quack_Cluster_half_KM objtblMobile_Quack_Cluster_half_KM);
void DeletetblMobile_Quack_Cluster_half_KM(tblMobile_Quack_Cluster_half_KM objtblMobile_Quack_Cluster_half_KM);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
