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
public class QuackClusters_1KMService : IQuackClusters_1KMService
{
private readonly IQuackClusters_1KMRepository _QuackClusters_1KMRepository;
private readonly IUnitofWork _unitOfWork;
public QuackClusters_1KMService(IQuackClusters_1KMRepository objQuackClusters_1KMRepository, IUnitofWork unitOfWork)
{
 _QuackClusters_1KMRepository = objQuackClusters_1KMRepository;
 _unitOfWork = unitOfWork;
}
#region IQuackClusters_1KMService Members
public IEnumerable<QuackClusters_1KM> GetQuackClusters_1KMs()
{
 return _QuackClusters_1KMRepository.GetAll();
}
public IQueryable<QuackClusters_1KM> GetQuackClusters_1KMs(Expression<Func<QuackClusters_1KM, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _QuackClusters_1KMRepository.GetMany(where);
}
public QuackClusters_1KM GetQuackClusters_1KMById(int id)
{
 return _QuackClusters_1KMRepository.GetById(id);
}
public void InsertQuackClusters_1KM(QuackClusters_1KM objQuackClusters_1KM)
{
_QuackClusters_1KMRepository.Add(objQuackClusters_1KM);
_unitOfWork.Commit();
}
public void InsertBulkQuackClusters_1KM(IEnumerable<QuackClusters_1KM> objQuackClusters_1KM)
{
foreach (var item in objQuackClusters_1KM)
{
 _QuackClusters_1KMRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateQuackClusters_1KM(QuackClusters_1KM objQuackClusters_1KM)
{
   _QuackClusters_1KMRepository.Update(objQuackClusters_1KM);
   _unitOfWork.Commit();
 }
public void DeleteQuackClusters_1KM(QuackClusters_1KM objQuackClusters_1KM)
{
    _QuackClusters_1KMRepository.Delete(objQuackClusters_1KM);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _QuackClusters_1KMRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _QuackClusters_1KMRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_QuackClusters_1KMRepository != null)
       {
           _QuackClusters_1KMRepository.Dispose();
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
 ~QuackClusters_1KMService()
 {
     Dispose();
 }
}
}
