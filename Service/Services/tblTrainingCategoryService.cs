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
public class tblTrainingCategoryService : ItblTrainingCategoryService
{
private readonly ItblTrainingCategoryRepository _tblTrainingCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblTrainingCategoryService(ItblTrainingCategoryRepository objtblTrainingCategoryRepository, IUnitofWork unitOfWork)
{
 _tblTrainingCategoryRepository = objtblTrainingCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTrainingCategoryService Members
public IEnumerable<tblTrainingCategory> GettblTrainingCategorys()
{
 return _tblTrainingCategoryRepository.GetAll();
}
public IQueryable<tblTrainingCategory> GettblTrainingCategorys(Expression<Func<tblTrainingCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTrainingCategoryRepository.GetMany(where);
}
public tblTrainingCategory GettblTrainingCategoryById(int id)
{
 return _tblTrainingCategoryRepository.GetById(id);
}
public void InserttblTrainingCategory(tblTrainingCategory objtblTrainingCategory)
{
_tblTrainingCategoryRepository.Add(objtblTrainingCategory);
_unitOfWork.Commit();
}
public void InsertBulktblTrainingCategory(IEnumerable<tblTrainingCategory> objtblTrainingCategory)
{
foreach (var item in objtblTrainingCategory)
{
 _tblTrainingCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTrainingCategory(tblTrainingCategory objtblTrainingCategory)
{
   _tblTrainingCategoryRepository.Update(objtblTrainingCategory);
   _unitOfWork.Commit();
 }
public void DeletetblTrainingCategory(tblTrainingCategory objtblTrainingCategory)
{
    _tblTrainingCategoryRepository.Delete(objtblTrainingCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTrainingCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTrainingCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTrainingCategoryRepository != null)
       {
           _tblTrainingCategoryRepository.Dispose();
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
 ~tblTrainingCategoryService()
 {
     Dispose();
 }
}
}
