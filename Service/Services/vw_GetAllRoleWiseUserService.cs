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
public class vw_GetAllRoleWiseUserService : Ivw_GetAllRoleWiseUserService
{
private readonly Ivw_GetAllRoleWiseUserRepository _vw_GetAllRoleWiseUserRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllRoleWiseUserService(Ivw_GetAllRoleWiseUserRepository objvw_GetAllRoleWiseUserRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllRoleWiseUserRepository = objvw_GetAllRoleWiseUserRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllRoleWiseUserService Members
public IEnumerable<vw_GetAllRoleWiseUser> Getvw_GetAllRoleWiseUsers()
{
 return _vw_GetAllRoleWiseUserRepository.GetAll();
}
public IQueryable<vw_GetAllRoleWiseUser> Getvw_GetAllRoleWiseUsers(Expression<Func<vw_GetAllRoleWiseUser, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllRoleWiseUserRepository.GetMany(where);
}
public vw_GetAllRoleWiseUser Getvw_GetAllRoleWiseUserById(int id)
{
 return _vw_GetAllRoleWiseUserRepository.GetById(id);
}
public void Insertvw_GetAllRoleWiseUser(vw_GetAllRoleWiseUser objvw_GetAllRoleWiseUser)
{
_vw_GetAllRoleWiseUserRepository.Add(objvw_GetAllRoleWiseUser);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllRoleWiseUser(IEnumerable<vw_GetAllRoleWiseUser> objvw_GetAllRoleWiseUser)
{
foreach (var item in objvw_GetAllRoleWiseUser)
{
 _vw_GetAllRoleWiseUserRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllRoleWiseUser(vw_GetAllRoleWiseUser objvw_GetAllRoleWiseUser)
{
   _vw_GetAllRoleWiseUserRepository.Update(objvw_GetAllRoleWiseUser);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllRoleWiseUser(vw_GetAllRoleWiseUser objvw_GetAllRoleWiseUser)
{
    _vw_GetAllRoleWiseUserRepository.Delete(objvw_GetAllRoleWiseUser);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllRoleWiseUserRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllRoleWiseUserRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllRoleWiseUserRepository != null)
       {
           _vw_GetAllRoleWiseUserRepository.Dispose();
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
 ~vw_GetAllRoleWiseUserService()
 {
     Dispose();
 }
}
}
