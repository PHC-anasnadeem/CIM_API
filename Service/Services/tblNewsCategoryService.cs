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
public class tblNewsCategoryService : ItblNewsCategoryService
{
private readonly ItblNewsCategoryRepository _tblNewsCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsCategoryService(ItblNewsCategoryRepository objtblNewsCategoryRepository, IUnitofWork unitOfWork)
{
 _tblNewsCategoryRepository = objtblNewsCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsCategoryService Members
public IEnumerable<tblNewsCategory> GettblNewsCategorys()
{
 return _tblNewsCategoryRepository.GetAll();
}
public IQueryable<tblNewsCategory> GettblNewsCategorys(Expression<Func<tblNewsCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsCategoryRepository.GetMany(where);
}
public tblNewsCategory GettblNewsCategoryById(int id)
{
 return _tblNewsCategoryRepository.GetById(id);
}
public void InserttblNewsCategory(tblNewsCategory objtblNewsCategory)
{
_tblNewsCategoryRepository.Add(objtblNewsCategory);
_unitOfWork.Commit();
}
public void InsertBulktblNewsCategory(IEnumerable<tblNewsCategory> objtblNewsCategory)
{
foreach (var item in objtblNewsCategory)
{
 _tblNewsCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsCategory(tblNewsCategory objtblNewsCategory)
{
   _tblNewsCategoryRepository.Update(objtblNewsCategory);
   _unitOfWork.Commit();
 }
public void DeletetblNewsCategory(tblNewsCategory objtblNewsCategory)
{
    _tblNewsCategoryRepository.Delete(objtblNewsCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsCategoryRepository != null)
       {
           _tblNewsCategoryRepository.Dispose();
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
 ~tblNewsCategoryService()
 {
     Dispose();
 }
}
}
