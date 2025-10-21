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
public class DashboardUserService : IDashboardUserService
{
private readonly IDashboardUserRepository _DashboardUserRepository;
private readonly IUnitofWork _unitOfWork;
public DashboardUserService(IDashboardUserRepository objDashboardUserRepository, IUnitofWork unitOfWork)
{
 _DashboardUserRepository = objDashboardUserRepository;
 _unitOfWork = unitOfWork;
}
#region IDashboardUserService Members
public IEnumerable<DashboardUser> GetDashboardUsers()
{
 return _DashboardUserRepository.GetAll();
}
public IQueryable<DashboardUser> GetDashboardUsers(Expression<Func<DashboardUser, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _DashboardUserRepository.GetMany(where);
}
public DashboardUser GetDashboardUserById(int id)
{
 return _DashboardUserRepository.GetById(id);
}
public void InsertDashboardUser(DashboardUser objDashboardUser)
{
_DashboardUserRepository.Add(objDashboardUser);
_unitOfWork.Commit();
}
public void InsertBulkDashboardUser(IEnumerable<DashboardUser> objDashboardUser)
{
foreach (var item in objDashboardUser)
{
 _DashboardUserRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateDashboardUser(DashboardUser objDashboardUser)
{
   _DashboardUserRepository.Update(objDashboardUser);
   _unitOfWork.Commit();
 }
public void DeleteDashboardUser(DashboardUser objDashboardUser)
{
    _DashboardUserRepository.Delete(objDashboardUser);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _DashboardUserRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _DashboardUserRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_DashboardUserRepository != null)
       {
           _DashboardUserRepository.Dispose();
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
 ~DashboardUserService()
 {
     Dispose();
 }
}
}
