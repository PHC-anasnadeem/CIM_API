using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class tblMobile_Quack_Cluster_half_KMService : ItblMobile_Quack_Cluster_half_KMService
{
private readonly ItblMobile_Quack_Cluster_half_KMRepository _tblMobile_Quack_Cluster_half_KMRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobile_Quack_Cluster_half_KMService(ItblMobile_Quack_Cluster_half_KMRepository objtblMobile_Quack_Cluster_half_KMRepository, IUnitofWork unitOfWork)
{
 _tblMobile_Quack_Cluster_half_KMRepository = objtblMobile_Quack_Cluster_half_KMRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobile_Quack_Cluster_half_KMService Members
public IEnumerable<tblMobile_Quack_Cluster_half_KM> GettblMobile_Quack_Cluster_half_KMs()
{
 return _tblMobile_Quack_Cluster_half_KMRepository.GetAll();
}
public IQueryable<tblMobile_Quack_Cluster_half_KM> GettblMobile_Quack_Cluster_half_KMs(Expression<Func<tblMobile_Quack_Cluster_half_KM, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobile_Quack_Cluster_half_KMRepository.GetMany(where);
}
public tblMobile_Quack_Cluster_half_KM GettblMobile_Quack_Cluster_half_KMById(int id)
{
 return _tblMobile_Quack_Cluster_half_KMRepository.GetById(id);
}
public void InserttblMobile_Quack_Cluster_half_KM(tblMobile_Quack_Cluster_half_KM objtblMobile_Quack_Cluster_half_KM)
{
_tblMobile_Quack_Cluster_half_KMRepository.Add(objtblMobile_Quack_Cluster_half_KM);
_unitOfWork.Commit();
}
public void InsertBulktblMobile_Quack_Cluster_half_KM(IEnumerable<tblMobile_Quack_Cluster_half_KM> objtblMobile_Quack_Cluster_half_KM)
{
foreach (var item in objtblMobile_Quack_Cluster_half_KM)
{
 _tblMobile_Quack_Cluster_half_KMRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobile_Quack_Cluster_half_KM(tblMobile_Quack_Cluster_half_KM objtblMobile_Quack_Cluster_half_KM)
{
   _tblMobile_Quack_Cluster_half_KMRepository.Update(objtblMobile_Quack_Cluster_half_KM);
   _unitOfWork.Commit();
 }
public void DeletetblMobile_Quack_Cluster_half_KM(tblMobile_Quack_Cluster_half_KM objtblMobile_Quack_Cluster_half_KM)
{
    _tblMobile_Quack_Cluster_half_KMRepository.Delete(objtblMobile_Quack_Cluster_half_KM);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobile_Quack_Cluster_half_KMRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobile_Quack_Cluster_half_KMRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobile_Quack_Cluster_half_KMRepository != null)
       {
           _tblMobile_Quack_Cluster_half_KMRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~tblMobile_Quack_Cluster_half_KMService()
 {
     Dispose();
 }
}
}
