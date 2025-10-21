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
public class tblPublic_PrivateService : ItblPublic_PrivateService
{
private readonly ItblPublic_PrivateRepository _tblPublic_PrivateRepository;
private readonly IUnitofWork _unitOfWork;
public tblPublic_PrivateService(ItblPublic_PrivateRepository objtblPublic_PrivateRepository, IUnitofWork unitOfWork)
{
 _tblPublic_PrivateRepository = objtblPublic_PrivateRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPublic_PrivateService Members
public IEnumerable<tblPublic_Private> GettblPublic_Privates()
{
 return _tblPublic_PrivateRepository.GetAll();
}
public IQueryable<tblPublic_Private> GettblPublic_Privates(Expression<Func<tblPublic_Private, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPublic_PrivateRepository.GetMany(where);
}
public tblPublic_Private GettblPublic_PrivateById(int id)
{
 return _tblPublic_PrivateRepository.GetById(id);
}
public void InserttblPublic_Private(tblPublic_Private objtblPublic_Private)
{
_tblPublic_PrivateRepository.Add(objtblPublic_Private);
_unitOfWork.Commit();
}
public void InsertBulktblPublic_Private(IEnumerable<tblPublic_Private> objtblPublic_Private)
{
foreach (var item in objtblPublic_Private)
{
 _tblPublic_PrivateRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPublic_Private(tblPublic_Private objtblPublic_Private)
{
   _tblPublic_PrivateRepository.Update(objtblPublic_Private);
   _unitOfWork.Commit();
 }
public void DeletetblPublic_Private(tblPublic_Private objtblPublic_Private)
{
    _tblPublic_PrivateRepository.Delete(objtblPublic_Private);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPublic_PrivateRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPublic_PrivateRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPublic_PrivateRepository != null)
       {
           _tblPublic_PrivateRepository.Dispose();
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
 ~tblPublic_PrivateService()
 {
     Dispose();
 }
}
}
