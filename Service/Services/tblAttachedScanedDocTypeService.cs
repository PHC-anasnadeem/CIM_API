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
public class tblAttachedScanedDocTypeService : ItblAttachedScanedDocTypeService
{
private readonly ItblAttachedScanedDocTypeRepository _tblAttachedScanedDocTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblAttachedScanedDocTypeService(ItblAttachedScanedDocTypeRepository objtblAttachedScanedDocTypeRepository, IUnitofWork unitOfWork)
{
 _tblAttachedScanedDocTypeRepository = objtblAttachedScanedDocTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAttachedScanedDocTypeService Members
public IEnumerable<tblAttachedScanedDocType> GettblAttachedScanedDocTypes()
{
 return _tblAttachedScanedDocTypeRepository.GetAll();
}
public IQueryable<tblAttachedScanedDocType> GettblAttachedScanedDocTypes(Expression<Func<tblAttachedScanedDocType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAttachedScanedDocTypeRepository.GetMany(where);
}
public tblAttachedScanedDocType GettblAttachedScanedDocTypeById(int id)
{
 return _tblAttachedScanedDocTypeRepository.GetById(id);
}
public void InserttblAttachedScanedDocType(tblAttachedScanedDocType objtblAttachedScanedDocType)
{
_tblAttachedScanedDocTypeRepository.Add(objtblAttachedScanedDocType);
_unitOfWork.Commit();
}
public void InsertBulktblAttachedScanedDocType(IEnumerable<tblAttachedScanedDocType> objtblAttachedScanedDocType)
{
foreach (var item in objtblAttachedScanedDocType)
{
 _tblAttachedScanedDocTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAttachedScanedDocType(tblAttachedScanedDocType objtblAttachedScanedDocType)
{
   _tblAttachedScanedDocTypeRepository.Update(objtblAttachedScanedDocType);
   _unitOfWork.Commit();
 }
public void DeletetblAttachedScanedDocType(tblAttachedScanedDocType objtblAttachedScanedDocType)
{
    _tblAttachedScanedDocTypeRepository.Delete(objtblAttachedScanedDocType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAttachedScanedDocTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAttachedScanedDocTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAttachedScanedDocTypeRepository != null)
       {
           _tblAttachedScanedDocTypeRepository.Dispose();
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
 ~tblAttachedScanedDocTypeService()
 {
     Dispose();
 }
}
}
