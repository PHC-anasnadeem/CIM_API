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
public class tblAQCFineCollectionService : ItblAQCFineCollectionService
{
private readonly ItblAQCFineCollectionRepository _tblAQCFineCollectionRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCFineCollectionService(ItblAQCFineCollectionRepository objtblAQCFineCollectionRepository, IUnitofWork unitOfWork)
{
 _tblAQCFineCollectionRepository = objtblAQCFineCollectionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCFineCollectionService Members
public IEnumerable<tblAQCFineCollection> GettblAQCFineCollections()
{
 return _tblAQCFineCollectionRepository.GetAll();
}
public IQueryable<tblAQCFineCollection> GettblAQCFineCollections(Expression<Func<tblAQCFineCollection, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCFineCollectionRepository.GetMany(where);
}
public tblAQCFineCollection GettblAQCFineCollectionById(int id)
{
 return _tblAQCFineCollectionRepository.GetById(id);
}
public void InserttblAQCFineCollection(tblAQCFineCollection objtblAQCFineCollection)
{
_tblAQCFineCollectionRepository.Add(objtblAQCFineCollection);
_unitOfWork.Commit();
}
public void InsertBulktblAQCFineCollection(IEnumerable<tblAQCFineCollection> objtblAQCFineCollection)
{
foreach (var item in objtblAQCFineCollection)
{
 _tblAQCFineCollectionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCFineCollection(tblAQCFineCollection objtblAQCFineCollection)
{
   _tblAQCFineCollectionRepository.Update(objtblAQCFineCollection);
   _unitOfWork.Commit();
 }
public void DeletetblAQCFineCollection(tblAQCFineCollection objtblAQCFineCollection)
{
    _tblAQCFineCollectionRepository.Delete(objtblAQCFineCollection);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCFineCollectionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCFineCollectionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCFineCollectionRepository != null)
       {
           _tblAQCFineCollectionRepository.Dispose();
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
 ~tblAQCFineCollectionService()
 {
     Dispose();
 }
}
}
