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
public class tblMobileRoleService : ItblMobileRoleService
{
private readonly ItblMobileRoleRepository _tblMobileRoleRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileRoleService(ItblMobileRoleRepository objtblMobileRoleRepository, IUnitofWork unitOfWork)
{
 _tblMobileRoleRepository = objtblMobileRoleRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileRoleService Members
public IEnumerable<tblMobileRole> GettblMobileRoles()
{
 return _tblMobileRoleRepository.GetAll();
}
public IQueryable<tblMobileRole> GettblMobileRoles(Expression<Func<tblMobileRole, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileRoleRepository.GetMany(where);
}
public tblMobileRole GettblMobileRoleById(int id)
{
 return _tblMobileRoleRepository.GetById(id);
}
public void InserttblMobileRole(tblMobileRole objtblMobileRole)
{
_tblMobileRoleRepository.Add(objtblMobileRole);
_unitOfWork.Commit();
}
public void InsertBulktblMobileRole(IEnumerable<tblMobileRole> objtblMobileRole)
{
foreach (var item in objtblMobileRole)
{
 _tblMobileRoleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileRole(tblMobileRole objtblMobileRole)
{
   _tblMobileRoleRepository.Update(objtblMobileRole);
   _unitOfWork.Commit();
 }
public void DeletetblMobileRole(tblMobileRole objtblMobileRole)
{
    _tblMobileRoleRepository.Delete(objtblMobileRole);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileRoleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileRoleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileRoleRepository != null)
       {
           _tblMobileRoleRepository.Dispose();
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
 ~tblMobileRoleService()
 {
     Dispose();
 }
}
}
