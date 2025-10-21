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
public class tblLicensingSearchQueryService : ItblLicensingSearchQueryService
{
private readonly ItblLicensingSearchQueryRepository _tblLicensingSearchQueryRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensingSearchQueryService(ItblLicensingSearchQueryRepository objtblLicensingSearchQueryRepository, IUnitofWork unitOfWork)
{
 _tblLicensingSearchQueryRepository = objtblLicensingSearchQueryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensingSearchQueryService Members
public IEnumerable<tblLicensingSearchQuery> GettblLicensingSearchQuerys()
{
 return _tblLicensingSearchQueryRepository.GetAll();
}
public IQueryable<tblLicensingSearchQuery> GettblLicensingSearchQuerys(Expression<Func<tblLicensingSearchQuery, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensingSearchQueryRepository.GetMany(where);
}
public tblLicensingSearchQuery GettblLicensingSearchQueryById(int id)
{
 return _tblLicensingSearchQueryRepository.GetById(id);
}
public void InserttblLicensingSearchQuery(tblLicensingSearchQuery objtblLicensingSearchQuery)
{
_tblLicensingSearchQueryRepository.Add(objtblLicensingSearchQuery);
_unitOfWork.Commit();
}
public void InsertBulktblLicensingSearchQuery(IEnumerable<tblLicensingSearchQuery> objtblLicensingSearchQuery)
{
foreach (var item in objtblLicensingSearchQuery)
{
 _tblLicensingSearchQueryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensingSearchQuery(tblLicensingSearchQuery objtblLicensingSearchQuery)
{
   _tblLicensingSearchQueryRepository.Update(objtblLicensingSearchQuery);
   _unitOfWork.Commit();
 }
public void DeletetblLicensingSearchQuery(tblLicensingSearchQuery objtblLicensingSearchQuery)
{
    _tblLicensingSearchQueryRepository.Delete(objtblLicensingSearchQuery);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensingSearchQueryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensingSearchQueryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensingSearchQueryRepository != null)
       {
           _tblLicensingSearchQueryRepository.Dispose();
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
 ~tblLicensingSearchQueryService()
 {
     Dispose();
 }
}
}
