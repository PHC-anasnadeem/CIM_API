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
public class UnregisterClusters_250MService : IUnregisterClusters_250MService
{
private readonly IUnregisterClusters_250MRepository _UnregisterClusters_250MRepository;
private readonly IUnitofWork _unitOfWork;
public UnregisterClusters_250MService(IUnregisterClusters_250MRepository objUnregisterClusters_250MRepository, IUnitofWork unitOfWork)
{
 _UnregisterClusters_250MRepository = objUnregisterClusters_250MRepository;
 _unitOfWork = unitOfWork;
}
#region IUnregisterClusters_250MService Members
public IEnumerable<UnregisterClusters_250M> GetUnregisterClusters_250Ms()
{
 return _UnregisterClusters_250MRepository.GetAll();
}
public IQueryable<UnregisterClusters_250M> GetUnregisterClusters_250Ms(Expression<Func<UnregisterClusters_250M, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _UnregisterClusters_250MRepository.GetMany(where);
}
public UnregisterClusters_250M GetUnregisterClusters_250MById(int id)
{
 return _UnregisterClusters_250MRepository.GetById(id);
}
public void InsertUnregisterClusters_250M(UnregisterClusters_250M objUnregisterClusters_250M)
{
_UnregisterClusters_250MRepository.Add(objUnregisterClusters_250M);
_unitOfWork.Commit();
}
public void InsertBulkUnregisterClusters_250M(IEnumerable<UnregisterClusters_250M> objUnregisterClusters_250M)
{
foreach (var item in objUnregisterClusters_250M)
{
 _UnregisterClusters_250MRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateUnregisterClusters_250M(UnregisterClusters_250M objUnregisterClusters_250M)
{
   _UnregisterClusters_250MRepository.Update(objUnregisterClusters_250M);
   _unitOfWork.Commit();
 }
public void DeleteUnregisterClusters_250M(UnregisterClusters_250M objUnregisterClusters_250M)
{
    _UnregisterClusters_250MRepository.Delete(objUnregisterClusters_250M);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _UnregisterClusters_250MRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _UnregisterClusters_250MRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_UnregisterClusters_250MRepository != null)
       {
           _UnregisterClusters_250MRepository.Dispose();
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
 ~UnregisterClusters_250MService()
 {
     Dispose();
 }
}
}
