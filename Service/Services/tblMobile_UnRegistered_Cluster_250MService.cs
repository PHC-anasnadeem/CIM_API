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
public class tblMobile_UnRegistered_Cluster_250MService : ItblMobile_UnRegistered_Cluster_250MService
{
private readonly ItblMobile_UnRegistered_Cluster_250MRepository _tblMobile_UnRegistered_Cluster_250MRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobile_UnRegistered_Cluster_250MService(ItblMobile_UnRegistered_Cluster_250MRepository objtblMobile_UnRegistered_Cluster_250MRepository, IUnitofWork unitOfWork)
{
 _tblMobile_UnRegistered_Cluster_250MRepository = objtblMobile_UnRegistered_Cluster_250MRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobile_UnRegistered_Cluster_250MService Members
public IEnumerable<tblMobile_UnRegistered_Cluster_250M> GettblMobile_UnRegistered_Cluster_250Ms()
{
 return _tblMobile_UnRegistered_Cluster_250MRepository.GetAll();
}
public IQueryable<tblMobile_UnRegistered_Cluster_250M> GettblMobile_UnRegistered_Cluster_250Ms(Expression<Func<tblMobile_UnRegistered_Cluster_250M, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobile_UnRegistered_Cluster_250MRepository.GetMany(where);
}
public tblMobile_UnRegistered_Cluster_250M GettblMobile_UnRegistered_Cluster_250MById(int id)
{
 return _tblMobile_UnRegistered_Cluster_250MRepository.GetById(id);
}
public void InserttblMobile_UnRegistered_Cluster_250M(tblMobile_UnRegistered_Cluster_250M objtblMobile_UnRegistered_Cluster_250M)
{
_tblMobile_UnRegistered_Cluster_250MRepository.Add(objtblMobile_UnRegistered_Cluster_250M);
_unitOfWork.Commit();
}
public void InsertBulktblMobile_UnRegistered_Cluster_250M(IEnumerable<tblMobile_UnRegistered_Cluster_250M> objtblMobile_UnRegistered_Cluster_250M)
{
foreach (var item in objtblMobile_UnRegistered_Cluster_250M)
{
 _tblMobile_UnRegistered_Cluster_250MRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobile_UnRegistered_Cluster_250M(tblMobile_UnRegistered_Cluster_250M objtblMobile_UnRegistered_Cluster_250M)
{
   _tblMobile_UnRegistered_Cluster_250MRepository.Update(objtblMobile_UnRegistered_Cluster_250M);
   _unitOfWork.Commit();
 }
public void DeletetblMobile_UnRegistered_Cluster_250M(tblMobile_UnRegistered_Cluster_250M objtblMobile_UnRegistered_Cluster_250M)
{
    _tblMobile_UnRegistered_Cluster_250MRepository.Delete(objtblMobile_UnRegistered_Cluster_250M);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobile_UnRegistered_Cluster_250MRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobile_UnRegistered_Cluster_250MRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobile_UnRegistered_Cluster_250MRepository != null)
       {
           _tblMobile_UnRegistered_Cluster_250MRepository.Dispose();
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
 ~tblMobile_UnRegistered_Cluster_250MService()
 {
     Dispose();
 }
}
}
