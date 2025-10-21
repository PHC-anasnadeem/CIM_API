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
public class tblMobileSubCategoryLookupService : ItblMobileSubCategoryLookupService
{
private readonly ItblMobileSubCategoryLookupRepository _tblMobileSubCategoryLookupRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileSubCategoryLookupService(ItblMobileSubCategoryLookupRepository objtblMobileSubCategoryLookupRepository, IUnitofWork unitOfWork)
{
 _tblMobileSubCategoryLookupRepository = objtblMobileSubCategoryLookupRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileSubCategoryLookupService Members
public IEnumerable<tblMobileSubCategoryLookup> GettblMobileSubCategoryLookups()
{
 return _tblMobileSubCategoryLookupRepository.GetAll();
}
public IQueryable<tblMobileSubCategoryLookup> GettblMobileSubCategoryLookups(Expression<Func<tblMobileSubCategoryLookup, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileSubCategoryLookupRepository.GetMany(where);
}
public tblMobileSubCategoryLookup GettblMobileSubCategoryLookupById(int id)
{
 return _tblMobileSubCategoryLookupRepository.GetById(id);
}
public void InserttblMobileSubCategoryLookup(tblMobileSubCategoryLookup objtblMobileSubCategoryLookup)
{
_tblMobileSubCategoryLookupRepository.Add(objtblMobileSubCategoryLookup);
_unitOfWork.Commit();
}
public void InsertBulktblMobileSubCategoryLookup(IEnumerable<tblMobileSubCategoryLookup> objtblMobileSubCategoryLookup)
{
foreach (var item in objtblMobileSubCategoryLookup)
{
 _tblMobileSubCategoryLookupRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileSubCategoryLookup(tblMobileSubCategoryLookup objtblMobileSubCategoryLookup)
{
   _tblMobileSubCategoryLookupRepository.Update(objtblMobileSubCategoryLookup);
   _unitOfWork.Commit();
 }
public void DeletetblMobileSubCategoryLookup(tblMobileSubCategoryLookup objtblMobileSubCategoryLookup)
{
    _tblMobileSubCategoryLookupRepository.Delete(objtblMobileSubCategoryLookup);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileSubCategoryLookupRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileSubCategoryLookupRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileSubCategoryLookupRepository != null)
       {
           _tblMobileSubCategoryLookupRepository.Dispose();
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
 ~tblMobileSubCategoryLookupService()
 {
     Dispose();
 }
}
}
