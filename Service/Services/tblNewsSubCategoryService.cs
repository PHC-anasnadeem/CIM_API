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
public class tblNewsSubCategoryService : ItblNewsSubCategoryService
{
private readonly ItblNewsSubCategoryRepository _tblNewsSubCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsSubCategoryService(ItblNewsSubCategoryRepository objtblNewsSubCategoryRepository, IUnitofWork unitOfWork)
{
 _tblNewsSubCategoryRepository = objtblNewsSubCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsSubCategoryService Members
public IEnumerable<tblNewsSubCategory> GettblNewsSubCategorys()
{
 return _tblNewsSubCategoryRepository.GetAll();
}
public IQueryable<tblNewsSubCategory> GettblNewsSubCategorys(Expression<Func<tblNewsSubCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsSubCategoryRepository.GetMany(where);
}
public tblNewsSubCategory GettblNewsSubCategoryById(int id)
{
 return _tblNewsSubCategoryRepository.GetById(id);
}
public void InserttblNewsSubCategory(tblNewsSubCategory objtblNewsSubCategory)
{
_tblNewsSubCategoryRepository.Add(objtblNewsSubCategory);
_unitOfWork.Commit();
}
public void InsertBulktblNewsSubCategory(IEnumerable<tblNewsSubCategory> objtblNewsSubCategory)
{
foreach (var item in objtblNewsSubCategory)
{
 _tblNewsSubCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsSubCategory(tblNewsSubCategory objtblNewsSubCategory)
{
   _tblNewsSubCategoryRepository.Update(objtblNewsSubCategory);
   _unitOfWork.Commit();
 }
public void DeletetblNewsSubCategory(tblNewsSubCategory objtblNewsSubCategory)
{
    _tblNewsSubCategoryRepository.Delete(objtblNewsSubCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsSubCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsSubCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsSubCategoryRepository != null)
       {
           _tblNewsSubCategoryRepository.Dispose();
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
 ~tblNewsSubCategoryService()
 {
     Dispose();
 }
}
}
