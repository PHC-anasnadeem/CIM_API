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
public class tblMSDS_RequestTypeService : ItblMSDS_RequestTypeService
{
private readonly ItblMSDS_RequestTypeRepository _tblMSDS_RequestTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblMSDS_RequestTypeService(ItblMSDS_RequestTypeRepository objtblMSDS_RequestTypeRepository, IUnitofWork unitOfWork)
{
 _tblMSDS_RequestTypeRepository = objtblMSDS_RequestTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMSDS_RequestTypeService Members
public IEnumerable<tblMSDS_RequestType> GettblMSDS_RequestTypes()
{
 return _tblMSDS_RequestTypeRepository.GetAll();
}
public IQueryable<tblMSDS_RequestType> GettblMSDS_RequestTypes(Expression<Func<tblMSDS_RequestType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMSDS_RequestTypeRepository.GetMany(where);
}
public tblMSDS_RequestType GettblMSDS_RequestTypeById(int id)
{
 return _tblMSDS_RequestTypeRepository.GetById(id);
}
public void InserttblMSDS_RequestType(tblMSDS_RequestType objtblMSDS_RequestType)
{
_tblMSDS_RequestTypeRepository.Add(objtblMSDS_RequestType);
_unitOfWork.Commit();
}
public void InsertBulktblMSDS_RequestType(IEnumerable<tblMSDS_RequestType> objtblMSDS_RequestType)
{
foreach (var item in objtblMSDS_RequestType)
{
 _tblMSDS_RequestTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMSDS_RequestType(tblMSDS_RequestType objtblMSDS_RequestType)
{
   _tblMSDS_RequestTypeRepository.Update(objtblMSDS_RequestType);
   _unitOfWork.Commit();
 }
public void DeletetblMSDS_RequestType(tblMSDS_RequestType objtblMSDS_RequestType)
{
    _tblMSDS_RequestTypeRepository.Delete(objtblMSDS_RequestType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMSDS_RequestTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMSDS_RequestTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMSDS_RequestTypeRepository != null)
       {
           _tblMSDS_RequestTypeRepository.Dispose();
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
 ~tblMSDS_RequestTypeService()
 {
     Dispose();
 }
}
}
