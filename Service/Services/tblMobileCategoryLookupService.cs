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
public class tblMobileCategoryLookupService : ItblMobileCategoryLookupService
{
private readonly ItblMobileCategoryLookupRepository _tblMobileCategoryLookupRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileCategoryLookupService(ItblMobileCategoryLookupRepository objtblMobileCategoryLookupRepository, IUnitofWork unitOfWork)
{
 _tblMobileCategoryLookupRepository = objtblMobileCategoryLookupRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileCategoryLookupService Members
public IEnumerable<tblMobileCategoryLookup> GettblMobileCategoryLookups()
{
 return _tblMobileCategoryLookupRepository.GetAll();
}
public IQueryable<tblMobileCategoryLookup> GettblMobileCategoryLookups(Expression<Func<tblMobileCategoryLookup, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileCategoryLookupRepository.GetMany(where);
}
public tblMobileCategoryLookup GettblMobileCategoryLookupById(int id)
{
 return _tblMobileCategoryLookupRepository.GetById(id);
}
public void InserttblMobileCategoryLookup(tblMobileCategoryLookup objtblMobileCategoryLookup)
{
_tblMobileCategoryLookupRepository.Add(objtblMobileCategoryLookup);
_unitOfWork.Commit();
}
public void InsertBulktblMobileCategoryLookup(IEnumerable<tblMobileCategoryLookup> objtblMobileCategoryLookup)
{
foreach (var item in objtblMobileCategoryLookup)
{
 _tblMobileCategoryLookupRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileCategoryLookup(tblMobileCategoryLookup objtblMobileCategoryLookup)
{
   _tblMobileCategoryLookupRepository.Update(objtblMobileCategoryLookup);
   _unitOfWork.Commit();
 }
public void DeletetblMobileCategoryLookup(tblMobileCategoryLookup objtblMobileCategoryLookup)
{
    _tblMobileCategoryLookupRepository.Delete(objtblMobileCategoryLookup);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileCategoryLookupRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileCategoryLookupRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileCategoryLookupRepository != null)
       {
           _tblMobileCategoryLookupRepository.Dispose();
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
 ~tblMobileCategoryLookupService()
 {
     Dispose();
 }
}
}
