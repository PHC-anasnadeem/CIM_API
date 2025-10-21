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
public class vw_TestMobileUserService : Ivw_TestMobileUserService
{
private readonly Ivw_TestMobileUserRepository _vw_TestMobileUserRepository;
private readonly IUnitofWork _unitOfWork;
public vw_TestMobileUserService(Ivw_TestMobileUserRepository objvw_TestMobileUserRepository, IUnitofWork unitOfWork)
{
 _vw_TestMobileUserRepository = objvw_TestMobileUserRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_TestMobileUserService Members
public IEnumerable<vw_TestMobileUser> Getvw_TestMobileUsers()
{
 return _vw_TestMobileUserRepository.GetAll();
}
public IQueryable<vw_TestMobileUser> Getvw_TestMobileUsers(Expression<Func<vw_TestMobileUser, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_TestMobileUserRepository.GetMany(where);
}
public vw_TestMobileUser Getvw_TestMobileUserById(int id)
{
 return _vw_TestMobileUserRepository.GetById(id);
}
public void Insertvw_TestMobileUser(vw_TestMobileUser objvw_TestMobileUser)
{
_vw_TestMobileUserRepository.Add(objvw_TestMobileUser);
_unitOfWork.Commit();
}
public void InsertBulkvw_TestMobileUser(IEnumerable<vw_TestMobileUser> objvw_TestMobileUser)
{
foreach (var item in objvw_TestMobileUser)
{
 _vw_TestMobileUserRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_TestMobileUser(vw_TestMobileUser objvw_TestMobileUser)
{
   _vw_TestMobileUserRepository.Update(objvw_TestMobileUser);
   _unitOfWork.Commit();
 }
public void Deletevw_TestMobileUser(vw_TestMobileUser objvw_TestMobileUser)
{
    _vw_TestMobileUserRepository.Delete(objvw_TestMobileUser);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_TestMobileUserRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_TestMobileUserRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_TestMobileUserRepository != null)
       {
           _vw_TestMobileUserRepository.Dispose();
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
 ~vw_TestMobileUserService()
 {
     Dispose();
 }
}
}
