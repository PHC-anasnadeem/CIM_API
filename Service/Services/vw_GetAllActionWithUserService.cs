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
public class vw_GetAllActionWithUserService : Ivw_GetAllActionWithUserService
{
private readonly Ivw_GetAllActionWithUserRepository _vw_GetAllActionWithUserRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllActionWithUserService(Ivw_GetAllActionWithUserRepository objvw_GetAllActionWithUserRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllActionWithUserRepository = objvw_GetAllActionWithUserRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllActionWithUserService Members
public IEnumerable<vw_GetAllActionWithUser> Getvw_GetAllActionWithUsers()
{
 return _vw_GetAllActionWithUserRepository.GetAll();
}
public IQueryable<vw_GetAllActionWithUser> Getvw_GetAllActionWithUsers(Expression<Func<vw_GetAllActionWithUser, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllActionWithUserRepository.GetMany(where);
}
public vw_GetAllActionWithUser Getvw_GetAllActionWithUserById(int id)
{
 return _vw_GetAllActionWithUserRepository.GetById(id);
}
public void Insertvw_GetAllActionWithUser(vw_GetAllActionWithUser objvw_GetAllActionWithUser)
{
_vw_GetAllActionWithUserRepository.Add(objvw_GetAllActionWithUser);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllActionWithUser(IEnumerable<vw_GetAllActionWithUser> objvw_GetAllActionWithUser)
{
foreach (var item in objvw_GetAllActionWithUser)
{
 _vw_GetAllActionWithUserRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllActionWithUser(vw_GetAllActionWithUser objvw_GetAllActionWithUser)
{
   _vw_GetAllActionWithUserRepository.Update(objvw_GetAllActionWithUser);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllActionWithUser(vw_GetAllActionWithUser objvw_GetAllActionWithUser)
{
    _vw_GetAllActionWithUserRepository.Delete(objvw_GetAllActionWithUser);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllActionWithUserRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllActionWithUserRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllActionWithUserRepository != null)
       {
           _vw_GetAllActionWithUserRepository.Dispose();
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
 ~vw_GetAllActionWithUserService()
 {
     Dispose();
 }
}
}
