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
public class CombinedDistanceMatrixUnregistered250MService : ICombinedDistanceMatrixUnregistered250MService
{
private readonly ICombinedDistanceMatrixUnregistered250MRepository _CombinedDistanceMatrixUnregistered250MRepository;
private readonly IUnitofWork _unitOfWork;
public CombinedDistanceMatrixUnregistered250MService(ICombinedDistanceMatrixUnregistered250MRepository objCombinedDistanceMatrixUnregistered250MRepository, IUnitofWork unitOfWork)
{
 _CombinedDistanceMatrixUnregistered250MRepository = objCombinedDistanceMatrixUnregistered250MRepository;
 _unitOfWork = unitOfWork;
}
#region ICombinedDistanceMatrixUnregistered250MService Members
public IEnumerable<CombinedDistanceMatrixUnregistered250M> GetCombinedDistanceMatrixUnregistered250Ms()
{
 return _CombinedDistanceMatrixUnregistered250MRepository.GetAll();
}
public IQueryable<CombinedDistanceMatrixUnregistered250M> GetCombinedDistanceMatrixUnregistered250Ms(Expression<Func<CombinedDistanceMatrixUnregistered250M, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _CombinedDistanceMatrixUnregistered250MRepository.GetMany(where);
}
public CombinedDistanceMatrixUnregistered250M GetCombinedDistanceMatrixUnregistered250MById(int id)
{
 return _CombinedDistanceMatrixUnregistered250MRepository.GetById(id);
}
public void InsertCombinedDistanceMatrixUnregistered250M(CombinedDistanceMatrixUnregistered250M objCombinedDistanceMatrixUnregistered250M)
{
_CombinedDistanceMatrixUnregistered250MRepository.Add(objCombinedDistanceMatrixUnregistered250M);
_unitOfWork.Commit();
}
public void InsertBulkCombinedDistanceMatrixUnregistered250M(IEnumerable<CombinedDistanceMatrixUnregistered250M> objCombinedDistanceMatrixUnregistered250M)
{
foreach (var item in objCombinedDistanceMatrixUnregistered250M)
{
 _CombinedDistanceMatrixUnregistered250MRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCombinedDistanceMatrixUnregistered250M(CombinedDistanceMatrixUnregistered250M objCombinedDistanceMatrixUnregistered250M)
{
   _CombinedDistanceMatrixUnregistered250MRepository.Update(objCombinedDistanceMatrixUnregistered250M);
   _unitOfWork.Commit();
 }
public void DeleteCombinedDistanceMatrixUnregistered250M(CombinedDistanceMatrixUnregistered250M objCombinedDistanceMatrixUnregistered250M)
{
    _CombinedDistanceMatrixUnregistered250MRepository.Delete(objCombinedDistanceMatrixUnregistered250M);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _CombinedDistanceMatrixUnregistered250MRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _CombinedDistanceMatrixUnregistered250MRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_CombinedDistanceMatrixUnregistered250MRepository != null)
       {
           _CombinedDistanceMatrixUnregistered250MRepository.Dispose();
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
 ~CombinedDistanceMatrixUnregistered250MService()
 {
     Dispose();
 }
}
}
