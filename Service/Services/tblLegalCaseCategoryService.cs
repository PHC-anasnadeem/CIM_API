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
public class tblLegalCaseCategoryService : ItblLegalCaseCategoryService
{
private readonly ItblLegalCaseCategoryRepository _tblLegalCaseCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalCaseCategoryService(ItblLegalCaseCategoryRepository objtblLegalCaseCategoryRepository, IUnitofWork unitOfWork)
{
 _tblLegalCaseCategoryRepository = objtblLegalCaseCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalCaseCategoryService Members
public IEnumerable<tblLegalCaseCategory> GettblLegalCaseCategorys()
{
 return _tblLegalCaseCategoryRepository.GetAll();
}
public IQueryable<tblLegalCaseCategory> GettblLegalCaseCategorys(Expression<Func<tblLegalCaseCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalCaseCategoryRepository.GetMany(where);
}
public tblLegalCaseCategory GettblLegalCaseCategoryById(int id)
{
 return _tblLegalCaseCategoryRepository.GetById(id);
}
public void InserttblLegalCaseCategory(tblLegalCaseCategory objtblLegalCaseCategory)
{
_tblLegalCaseCategoryRepository.Add(objtblLegalCaseCategory);
_unitOfWork.Commit();
}
public void InsertBulktblLegalCaseCategory(IEnumerable<tblLegalCaseCategory> objtblLegalCaseCategory)
{
foreach (var item in objtblLegalCaseCategory)
{
 _tblLegalCaseCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalCaseCategory(tblLegalCaseCategory objtblLegalCaseCategory)
{
   _tblLegalCaseCategoryRepository.Update(objtblLegalCaseCategory);
   _unitOfWork.Commit();
 }
public void DeletetblLegalCaseCategory(tblLegalCaseCategory objtblLegalCaseCategory)
{
    _tblLegalCaseCategoryRepository.Delete(objtblLegalCaseCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalCaseCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalCaseCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalCaseCategoryRepository != null)
       {
           _tblLegalCaseCategoryRepository.Dispose();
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
 ~tblLegalCaseCategoryService()
 {
     Dispose();
 }
}
}
