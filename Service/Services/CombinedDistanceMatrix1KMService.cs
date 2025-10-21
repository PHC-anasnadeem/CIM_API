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
public class CombinedDistanceMatrix1KMService : ICombinedDistanceMatrix1KMService
{
private readonly ICombinedDistanceMatrix1KMRepository _CombinedDistanceMatrix1KMRepository;
private readonly IUnitofWork _unitOfWork;
public CombinedDistanceMatrix1KMService(ICombinedDistanceMatrix1KMRepository objCombinedDistanceMatrix1KMRepository, IUnitofWork unitOfWork)
{
 _CombinedDistanceMatrix1KMRepository = objCombinedDistanceMatrix1KMRepository;
 _unitOfWork = unitOfWork;
}
#region ICombinedDistanceMatrix1KMService Members
public IEnumerable<CombinedDistanceMatrix1KM> GetCombinedDistanceMatrix1KMs()
{
 return _CombinedDistanceMatrix1KMRepository.GetAll();
}
public IQueryable<CombinedDistanceMatrix1KM> GetCombinedDistanceMatrix1KMs(Expression<Func<CombinedDistanceMatrix1KM, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _CombinedDistanceMatrix1KMRepository.GetMany(where);
}
public CombinedDistanceMatrix1KM GetCombinedDistanceMatrix1KMById(int id)
{
 return _CombinedDistanceMatrix1KMRepository.GetById(id);
}
public void InsertCombinedDistanceMatrix1KM(CombinedDistanceMatrix1KM objCombinedDistanceMatrix1KM)
{
_CombinedDistanceMatrix1KMRepository.Add(objCombinedDistanceMatrix1KM);
_unitOfWork.Commit();
}
public void InsertBulkCombinedDistanceMatrix1KM(IEnumerable<CombinedDistanceMatrix1KM> objCombinedDistanceMatrix1KM)
{
foreach (var item in objCombinedDistanceMatrix1KM)
{
 _CombinedDistanceMatrix1KMRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCombinedDistanceMatrix1KM(CombinedDistanceMatrix1KM objCombinedDistanceMatrix1KM)
{
   _CombinedDistanceMatrix1KMRepository.Update(objCombinedDistanceMatrix1KM);
   _unitOfWork.Commit();
 }
public void DeleteCombinedDistanceMatrix1KM(CombinedDistanceMatrix1KM objCombinedDistanceMatrix1KM)
{
    _CombinedDistanceMatrix1KMRepository.Delete(objCombinedDistanceMatrix1KM);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _CombinedDistanceMatrix1KMRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _CombinedDistanceMatrix1KMRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_CombinedDistanceMatrix1KMRepository != null)
       {
           _CombinedDistanceMatrix1KMRepository.Dispose();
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
 ~CombinedDistanceMatrix1KMService()
 {
     Dispose();
 }
}
}
