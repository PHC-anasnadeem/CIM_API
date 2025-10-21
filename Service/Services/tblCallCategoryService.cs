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
public class tblCallCategoryService : ItblCallCategoryService
{
private readonly ItblCallCategoryRepository _tblCallCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblCallCategoryService(ItblCallCategoryRepository objtblCallCategoryRepository, IUnitofWork unitOfWork)
{
 _tblCallCategoryRepository = objtblCallCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCallCategoryService Members
public IEnumerable<tblCallCategory> GettblCallCategorys()
{
 return _tblCallCategoryRepository.GetAll();
}
public IQueryable<tblCallCategory> GettblCallCategorys(Expression<Func<tblCallCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCallCategoryRepository.GetMany(where);
}
public tblCallCategory GettblCallCategoryById(int id)
{
 return _tblCallCategoryRepository.GetById(id);
}
public void InserttblCallCategory(tblCallCategory objtblCallCategory)
{
_tblCallCategoryRepository.Add(objtblCallCategory);
_unitOfWork.Commit();
}
public void InsertBulktblCallCategory(IEnumerable<tblCallCategory> objtblCallCategory)
{
foreach (var item in objtblCallCategory)
{
 _tblCallCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCallCategory(tblCallCategory objtblCallCategory)
{
   _tblCallCategoryRepository.Update(objtblCallCategory);
   _unitOfWork.Commit();
 }
public void DeletetblCallCategory(tblCallCategory objtblCallCategory)
{
    _tblCallCategoryRepository.Delete(objtblCallCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCallCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCallCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCallCategoryRepository != null)
       {
           _tblCallCategoryRepository.Dispose();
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
 ~tblCallCategoryService()
 {
     Dispose();
 }
}
}
