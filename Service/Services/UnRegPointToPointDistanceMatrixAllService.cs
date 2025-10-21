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
public class UnRegPointToPointDistanceMatrixAllService : IUnRegPointToPointDistanceMatrixAllService
{
private readonly IUnRegPointToPointDistanceMatrixAllRepository _UnRegPointToPointDistanceMatrixAllRepository;
private readonly IUnitofWork _unitOfWork;
public UnRegPointToPointDistanceMatrixAllService(IUnRegPointToPointDistanceMatrixAllRepository objUnRegPointToPointDistanceMatrixAllRepository, IUnitofWork unitOfWork)
{
 _UnRegPointToPointDistanceMatrixAllRepository = objUnRegPointToPointDistanceMatrixAllRepository;
 _unitOfWork = unitOfWork;
}
#region IUnRegPointToPointDistanceMatrixAllService Members
public IEnumerable<UnRegPointToPointDistanceMatrixAll> GetUnRegPointToPointDistanceMatrixAlls()
{
 return _UnRegPointToPointDistanceMatrixAllRepository.GetAll();
}
public IQueryable<UnRegPointToPointDistanceMatrixAll> GetUnRegPointToPointDistanceMatrixAlls(Expression<Func<UnRegPointToPointDistanceMatrixAll, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _UnRegPointToPointDistanceMatrixAllRepository.GetMany(where);
}
public UnRegPointToPointDistanceMatrixAll GetUnRegPointToPointDistanceMatrixAllById(int id)
{
 return _UnRegPointToPointDistanceMatrixAllRepository.GetById(id);
}
public void InsertUnRegPointToPointDistanceMatrixAll(UnRegPointToPointDistanceMatrixAll objUnRegPointToPointDistanceMatrixAll)
{
_UnRegPointToPointDistanceMatrixAllRepository.Add(objUnRegPointToPointDistanceMatrixAll);
_unitOfWork.Commit();
}
public void InsertBulkUnRegPointToPointDistanceMatrixAll(IEnumerable<UnRegPointToPointDistanceMatrixAll> objUnRegPointToPointDistanceMatrixAll)
{
foreach (var item in objUnRegPointToPointDistanceMatrixAll)
{
 _UnRegPointToPointDistanceMatrixAllRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateUnRegPointToPointDistanceMatrixAll(UnRegPointToPointDistanceMatrixAll objUnRegPointToPointDistanceMatrixAll)
{
   _UnRegPointToPointDistanceMatrixAllRepository.Update(objUnRegPointToPointDistanceMatrixAll);
   _unitOfWork.Commit();
 }
public void DeleteUnRegPointToPointDistanceMatrixAll(UnRegPointToPointDistanceMatrixAll objUnRegPointToPointDistanceMatrixAll)
{
    _UnRegPointToPointDistanceMatrixAllRepository.Delete(objUnRegPointToPointDistanceMatrixAll);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _UnRegPointToPointDistanceMatrixAllRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _UnRegPointToPointDistanceMatrixAllRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_UnRegPointToPointDistanceMatrixAllRepository != null)
       {
           _UnRegPointToPointDistanceMatrixAllRepository.Dispose();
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
 ~UnRegPointToPointDistanceMatrixAllService()
 {
     Dispose();
 }
}
}
