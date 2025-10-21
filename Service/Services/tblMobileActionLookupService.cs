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
public class tblMobileActionLookupService : ItblMobileActionLookupService
{
private readonly ItblMobileActionLookupRepository _tblMobileActionLookupRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileActionLookupService(ItblMobileActionLookupRepository objtblMobileActionLookupRepository, IUnitofWork unitOfWork)
{
 _tblMobileActionLookupRepository = objtblMobileActionLookupRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileActionLookupService Members
public IEnumerable<tblMobileActionLookup> GettblMobileActionLookups()
{
 return _tblMobileActionLookupRepository.GetAll();
}
public IQueryable<tblMobileActionLookup> GettblMobileActionLookups(Expression<Func<tblMobileActionLookup, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileActionLookupRepository.GetMany(where);
}
public tblMobileActionLookup GettblMobileActionLookupById(int id)
{
 return _tblMobileActionLookupRepository.GetById(id);
}
public void InserttblMobileActionLookup(tblMobileActionLookup objtblMobileActionLookup)
{
_tblMobileActionLookupRepository.Add(objtblMobileActionLookup);
_unitOfWork.Commit();
}
public void InsertBulktblMobileActionLookup(IEnumerable<tblMobileActionLookup> objtblMobileActionLookup)
{
foreach (var item in objtblMobileActionLookup)
{
 _tblMobileActionLookupRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileActionLookup(tblMobileActionLookup objtblMobileActionLookup)
{
   _tblMobileActionLookupRepository.Update(objtblMobileActionLookup);
   _unitOfWork.Commit();
 }
public void DeletetblMobileActionLookup(tblMobileActionLookup objtblMobileActionLookup)
{
    _tblMobileActionLookupRepository.Delete(objtblMobileActionLookup);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileActionLookupRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileActionLookupRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileActionLookupRepository != null)
       {
           _tblMobileActionLookupRepository.Dispose();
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
 ~tblMobileActionLookupService()
 {
     Dispose();
 }
}
}
