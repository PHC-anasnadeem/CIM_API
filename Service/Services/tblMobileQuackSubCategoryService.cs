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
public class tblMobileQuackSubCategoryService : ItblMobileQuackSubCategoryService
{
private readonly ItblMobileQuackSubCategoryRepository _tblMobileQuackSubCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileQuackSubCategoryService(ItblMobileQuackSubCategoryRepository objtblMobileQuackSubCategoryRepository, IUnitofWork unitOfWork)
{
 _tblMobileQuackSubCategoryRepository = objtblMobileQuackSubCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileQuackSubCategoryService Members
public IEnumerable<tblMobileQuackSubCategory> GettblMobileQuackSubCategorys()
{
 return _tblMobileQuackSubCategoryRepository.GetAll();
}
public IQueryable<tblMobileQuackSubCategory> GettblMobileQuackSubCategorys(Expression<Func<tblMobileQuackSubCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileQuackSubCategoryRepository.GetMany(where);
}
public tblMobileQuackSubCategory GettblMobileQuackSubCategoryById(int id)
{
 return _tblMobileQuackSubCategoryRepository.GetById(id);
}
public void InserttblMobileQuackSubCategory(tblMobileQuackSubCategory objtblMobileQuackSubCategory)
{
_tblMobileQuackSubCategoryRepository.Add(objtblMobileQuackSubCategory);
_unitOfWork.Commit();
}
public void InsertBulktblMobileQuackSubCategory(IEnumerable<tblMobileQuackSubCategory> objtblMobileQuackSubCategory)
{
foreach (var item in objtblMobileQuackSubCategory)
{
 _tblMobileQuackSubCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileQuackSubCategory(tblMobileQuackSubCategory objtblMobileQuackSubCategory)
{
   _tblMobileQuackSubCategoryRepository.Update(objtblMobileQuackSubCategory);
   _unitOfWork.Commit();
 }
public void DeletetblMobileQuackSubCategory(tblMobileQuackSubCategory objtblMobileQuackSubCategory)
{
    _tblMobileQuackSubCategoryRepository.Delete(objtblMobileQuackSubCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileQuackSubCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileQuackSubCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileQuackSubCategoryRepository != null)
       {
           _tblMobileQuackSubCategoryRepository.Dispose();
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
 ~tblMobileQuackSubCategoryService()
 {
     Dispose();
 }
}
}
