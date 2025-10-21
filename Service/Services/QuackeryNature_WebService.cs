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
public class QuackeryNature_WebService : IQuackeryNature_WebService
{
private readonly IQuackeryNature_WebRepository _QuackeryNature_WebRepository;
private readonly IUnitofWork _unitOfWork;
public QuackeryNature_WebService(IQuackeryNature_WebRepository objQuackeryNature_WebRepository, IUnitofWork unitOfWork)
{
 _QuackeryNature_WebRepository = objQuackeryNature_WebRepository;
 _unitOfWork = unitOfWork;
}
#region IQuackeryNature_WebService Members
public IEnumerable<QuackeryNature_Web> GetQuackeryNature_Webs()
{
 return _QuackeryNature_WebRepository.GetAll();
}
public IQueryable<QuackeryNature_Web> GetQuackeryNature_Webs(Expression<Func<QuackeryNature_Web, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _QuackeryNature_WebRepository.GetMany(where);
}
public QuackeryNature_Web GetQuackeryNature_WebById(int id)
{
 return _QuackeryNature_WebRepository.GetById(id);
}
public void InsertQuackeryNature_Web(QuackeryNature_Web objQuackeryNature_Web)
{
_QuackeryNature_WebRepository.Add(objQuackeryNature_Web);
_unitOfWork.Commit();
}
public void InsertBulkQuackeryNature_Web(IEnumerable<QuackeryNature_Web> objQuackeryNature_Web)
{
foreach (var item in objQuackeryNature_Web)
{
 _QuackeryNature_WebRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateQuackeryNature_Web(QuackeryNature_Web objQuackeryNature_Web)
{
   _QuackeryNature_WebRepository.Update(objQuackeryNature_Web);
   _unitOfWork.Commit();
 }
public void DeleteQuackeryNature_Web(QuackeryNature_Web objQuackeryNature_Web)
{
    _QuackeryNature_WebRepository.Delete(objQuackeryNature_Web);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _QuackeryNature_WebRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _QuackeryNature_WebRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_QuackeryNature_WebRepository != null)
       {
           _QuackeryNature_WebRepository.Dispose();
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
 ~QuackeryNature_WebService()
 {
     Dispose();
 }
}
}
