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
public class tblReportCategoryService : ItblReportCategoryService
{
private readonly ItblReportCategoryRepository _tblReportCategoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblReportCategoryService(ItblReportCategoryRepository objtblReportCategoryRepository, IUnitofWork unitOfWork)
{
 _tblReportCategoryRepository = objtblReportCategoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReportCategoryService Members
public IEnumerable<tblReportCategory> GettblReportCategorys()
{
 return _tblReportCategoryRepository.GetAll();
}
public IQueryable<tblReportCategory> GettblReportCategorys(Expression<Func<tblReportCategory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReportCategoryRepository.GetMany(where);
}
public tblReportCategory GettblReportCategoryById(int id)
{
 return _tblReportCategoryRepository.GetById(id);
}
public void InserttblReportCategory(tblReportCategory objtblReportCategory)
{
_tblReportCategoryRepository.Add(objtblReportCategory);
_unitOfWork.Commit();
}
public void InsertBulktblReportCategory(IEnumerable<tblReportCategory> objtblReportCategory)
{
foreach (var item in objtblReportCategory)
{
 _tblReportCategoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReportCategory(tblReportCategory objtblReportCategory)
{
   _tblReportCategoryRepository.Update(objtblReportCategory);
   _unitOfWork.Commit();
 }
public void DeletetblReportCategory(tblReportCategory objtblReportCategory)
{
    _tblReportCategoryRepository.Delete(objtblReportCategory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReportCategoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReportCategoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReportCategoryRepository != null)
       {
           _tblReportCategoryRepository.Dispose();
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
 ~tblReportCategoryService()
 {
     Dispose();
 }
}
}
