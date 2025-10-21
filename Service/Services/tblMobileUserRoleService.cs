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
public class tblMobileUserRoleService : ItblMobileUserRoleService
{
private readonly ItblMobileUserRoleRepository _tblMobileUserRoleRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUserRoleService(ItblMobileUserRoleRepository objtblMobileUserRoleRepository, IUnitofWork unitOfWork)
{
 _tblMobileUserRoleRepository = objtblMobileUserRoleRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUserRoleService Members
public IEnumerable<tblMobileUserRole> GettblMobileUserRoles()
{
 return _tblMobileUserRoleRepository.GetAll();
}
public IQueryable<tblMobileUserRole> GettblMobileUserRoles(Expression<Func<tblMobileUserRole, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUserRoleRepository.GetMany(where);
}
public tblMobileUserRole GettblMobileUserRoleById(int id)
{
 return _tblMobileUserRoleRepository.GetById(id);
}
public void InserttblMobileUserRole(tblMobileUserRole objtblMobileUserRole)
{
_tblMobileUserRoleRepository.Add(objtblMobileUserRole);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUserRole(IEnumerable<tblMobileUserRole> objtblMobileUserRole)
{
foreach (var item in objtblMobileUserRole)
{
 _tblMobileUserRoleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUserRole(tblMobileUserRole objtblMobileUserRole)
{
   _tblMobileUserRoleRepository.Update(objtblMobileUserRole);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUserRole(tblMobileUserRole objtblMobileUserRole)
{
    _tblMobileUserRoleRepository.Delete(objtblMobileUserRole);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUserRoleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUserRoleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUserRoleRepository != null)
       {
           _tblMobileUserRoleRepository.Dispose();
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
 ~tblMobileUserRoleService()
 {
     Dispose();
 }
}
}
