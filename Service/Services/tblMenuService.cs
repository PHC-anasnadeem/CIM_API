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
public class tblMenuService : ItblMenuService
{
private readonly ItblMenuRepository _tblMenuRepository;
private readonly IUnitofWork _unitOfWork;
public tblMenuService(ItblMenuRepository objtblMenuRepository, IUnitofWork unitOfWork)
{
 _tblMenuRepository = objtblMenuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMenuService Members
public IEnumerable<tblMenu> GettblMenus()
{
 return _tblMenuRepository.GetAll();
}
public IQueryable<tblMenu> GettblMenus(Expression<Func<tblMenu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMenuRepository.GetMany(where);
}
public tblMenu GettblMenuById(int id)
{
 return _tblMenuRepository.GetById(id);
}
public void InserttblMenu(tblMenu objtblMenu)
{
_tblMenuRepository.Add(objtblMenu);
_unitOfWork.Commit();
}
public void InsertBulktblMenu(IEnumerable<tblMenu> objtblMenu)
{
foreach (var item in objtblMenu)
{
 _tblMenuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMenu(tblMenu objtblMenu)
{
   _tblMenuRepository.Update(objtblMenu);
   _unitOfWork.Commit();
 }
public void DeletetblMenu(tblMenu objtblMenu)
{
    _tblMenuRepository.Delete(objtblMenu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMenuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMenuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMenuRepository != null)
       {
           _tblMenuRepository.Dispose();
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
 ~tblMenuService()
 {
     Dispose();
 }
}
}
