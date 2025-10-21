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
public class CombinedDistanceMatrixService : ICombinedDistanceMatrixService
{
private readonly ICombinedDistanceMatrixRepository _CombinedDistanceMatrixRepository;
private readonly IUnitofWork _unitOfWork;
public CombinedDistanceMatrixService(ICombinedDistanceMatrixRepository objCombinedDistanceMatrixRepository, IUnitofWork unitOfWork)
{
 _CombinedDistanceMatrixRepository = objCombinedDistanceMatrixRepository;
 _unitOfWork = unitOfWork;
}
#region ICombinedDistanceMatrixService Members
public IEnumerable<CombinedDistanceMatrix> GetCombinedDistanceMatrixs()
{
 return _CombinedDistanceMatrixRepository.GetAll();
}
public IQueryable<CombinedDistanceMatrix> GetCombinedDistanceMatrixs(Expression<Func<CombinedDistanceMatrix, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _CombinedDistanceMatrixRepository.GetMany(where);
}
public CombinedDistanceMatrix GetCombinedDistanceMatrixById(int id)
{
 return _CombinedDistanceMatrixRepository.GetById(id);
}
public void InsertCombinedDistanceMatrix(CombinedDistanceMatrix objCombinedDistanceMatrix)
{
_CombinedDistanceMatrixRepository.Add(objCombinedDistanceMatrix);
_unitOfWork.Commit();
}
public void InsertBulkCombinedDistanceMatrix(IEnumerable<CombinedDistanceMatrix> objCombinedDistanceMatrix)
{
foreach (var item in objCombinedDistanceMatrix)
{
 _CombinedDistanceMatrixRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCombinedDistanceMatrix(CombinedDistanceMatrix objCombinedDistanceMatrix)
{
   _CombinedDistanceMatrixRepository.Update(objCombinedDistanceMatrix);
   _unitOfWork.Commit();
 }
public void DeleteCombinedDistanceMatrix(CombinedDistanceMatrix objCombinedDistanceMatrix)
{
    _CombinedDistanceMatrixRepository.Delete(objCombinedDistanceMatrix);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _CombinedDistanceMatrixRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _CombinedDistanceMatrixRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_CombinedDistanceMatrixRepository != null)
       {
           _CombinedDistanceMatrixRepository.Dispose();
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
 ~CombinedDistanceMatrixService()
 {
     Dispose();
 }
}
}
