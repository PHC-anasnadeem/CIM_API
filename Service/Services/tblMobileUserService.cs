using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
using Microsoft.Data.SqlClient;
namespace Service.Services
{
public class tblMobileUserService : ItblMobileUserService
{
private readonly ItblMobileUserRepository _tblMobileUserRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUserService(ItblMobileUserRepository objtblMobileUserRepository, IUnitofWork unitOfWork)
{
 _tblMobileUserRepository = objtblMobileUserRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUserService Members
public IEnumerable<tblMobileUser> GettblMobileUsers()
{
 return _tblMobileUserRepository.GetAll();
}
public IQueryable<tblMobileUser> GettblMobileUsers(Expression<Func<tblMobileUser, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUserRepository.GetMany(where);
}
public tblMobileUser GettblMobileUserById(int id)
{
 return _tblMobileUserRepository.GetById(id);
}
public void InserttblMobileUser(tblMobileUser objtblMobileUser)
{
_tblMobileUserRepository.Add(objtblMobileUser);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUser(IEnumerable<tblMobileUser> objtblMobileUser)
{
foreach (var item in objtblMobileUser)
{
 _tblMobileUserRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUser(tblMobileUser objtblMobileUser)
{
   _tblMobileUserRepository.Update(objtblMobileUser);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUser(tblMobileUser objtblMobileUser)
{
    _tblMobileUserRepository.Delete(objtblMobileUser);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUserRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUserRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUserRepository != null)
       {
           _tblMobileUserRepository.Dispose();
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
 ~tblMobileUserService()
 {
     Dispose();
 }
}
}
