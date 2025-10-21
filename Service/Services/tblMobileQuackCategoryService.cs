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
public class tblMobileQuackCategoryService : ItblMobileQuackCategoryService
{
private readonly ItblMobileQuackCategoryRepository _tblMobileQuackCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileQuackCategoryService(ItblMobileQuackCategoryRepository objtblMobileQuackCategoryRepository, IUnitofWork unitOfWork)
{
 _tblMobileQuackCategoryRepository = objtblMobileQuackCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileQuackCategoryService Members
public IEnumerable<tblMobileQuackCategory> GettblMobileQuackCategorys()
{
 return _tblMobileQuackCategoryRepository.GetAll();
}
public IQueryable<tblMobileQuackCategory> GettblMobileQuackCategorys(Expression<Func<tblMobileQuackCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileQuackCategoryRepository.GetMany(where);
}
public tblMobileQuackCategory GettblMobileQuackCategoryById(int id)
{
 return _tblMobileQuackCategoryRepository.GetById(id);
}
public void InserttblMobileQuackCategory(tblMobileQuackCategory objtblMobileQuackCategory)
{
_tblMobileQuackCategoryRepository.Add(objtblMobileQuackCategory);
_unitOfWork.Commit();
}
public void InsertBulktblMobileQuackCategory(IEnumerable<tblMobileQuackCategory> objtblMobileQuackCategory)
{
foreach (var item in objtblMobileQuackCategory)
{
 _tblMobileQuackCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileQuackCategory(tblMobileQuackCategory objtblMobileQuackCategory)
{
   _tblMobileQuackCategoryRepository.Update(objtblMobileQuackCategory);
   _unitOfWork.Commit();
 }
public void DeletetblMobileQuackCategory(tblMobileQuackCategory objtblMobileQuackCategory)
{
    _tblMobileQuackCategoryRepository.Delete(objtblMobileQuackCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileQuackCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileQuackCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileQuackCategoryRepository != null)
       {
           _tblMobileQuackCategoryRepository.Dispose();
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
 ~tblMobileQuackCategoryService()
 {
     Dispose();
 }
}
}
