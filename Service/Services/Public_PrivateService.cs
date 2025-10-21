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
public class Public_PrivateService : IPublic_PrivateService
{
private readonly IPublic_PrivateRepository _Public_PrivateRepository;
private readonly IUnitofWork _unitOfWork;
public Public_PrivateService(IPublic_PrivateRepository objPublic_PrivateRepository, IUnitofWork unitOfWork)
{
 _Public_PrivateRepository = objPublic_PrivateRepository;
 _unitOfWork = unitOfWork;
}
#region IPublic_PrivateService Members
public IEnumerable<Public_Private> GetPublic_Privates()
{
 return _Public_PrivateRepository.GetAll();
}
public IQueryable<Public_Private> GetPublic_Privates(Expression<Func<Public_Private, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Public_PrivateRepository.GetMany(where);
}
public Public_Private GetPublic_PrivateById(int id)
{
 return _Public_PrivateRepository.GetById(id);
}
public void InsertPublic_Private(Public_Private objPublic_Private)
{
_Public_PrivateRepository.Add(objPublic_Private);
_unitOfWork.Commit();
}
public void InsertBulkPublic_Private(IEnumerable<Public_Private> objPublic_Private)
{
foreach (var item in objPublic_Private)
{
 _Public_PrivateRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePublic_Private(Public_Private objPublic_Private)
{
   _Public_PrivateRepository.Update(objPublic_Private);
   _unitOfWork.Commit();
 }
public void DeletePublic_Private(Public_Private objPublic_Private)
{
    _Public_PrivateRepository.Delete(objPublic_Private);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Public_PrivateRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Public_PrivateRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Public_PrivateRepository != null)
       {
           _Public_PrivateRepository.Dispose();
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
 ~Public_PrivateService()
 {
     Dispose();
 }
}
}
