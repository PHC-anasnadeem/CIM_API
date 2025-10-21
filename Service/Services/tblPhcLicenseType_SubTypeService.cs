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
public class tblPhcLicenseType_SubTypeService : ItblPhcLicenseType_SubTypeService
{
private readonly ItblPhcLicenseType_SubTypeRepository _tblPhcLicenseType_SubTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblPhcLicenseType_SubTypeService(ItblPhcLicenseType_SubTypeRepository objtblPhcLicenseType_SubTypeRepository, IUnitofWork unitOfWork)
{
 _tblPhcLicenseType_SubTypeRepository = objtblPhcLicenseType_SubTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPhcLicenseType_SubTypeService Members
public IEnumerable<tblPhcLicenseType_SubType> GettblPhcLicenseType_SubTypes()
{
 return _tblPhcLicenseType_SubTypeRepository.GetAll();
}
public IQueryable<tblPhcLicenseType_SubType> GettblPhcLicenseType_SubTypes(Expression<Func<tblPhcLicenseType_SubType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPhcLicenseType_SubTypeRepository.GetMany(where);
}
public tblPhcLicenseType_SubType GettblPhcLicenseType_SubTypeById(int id)
{
 return _tblPhcLicenseType_SubTypeRepository.GetById(id);
}
public void InserttblPhcLicenseType_SubType(tblPhcLicenseType_SubType objtblPhcLicenseType_SubType)
{
_tblPhcLicenseType_SubTypeRepository.Add(objtblPhcLicenseType_SubType);
_unitOfWork.Commit();
}
public void InsertBulktblPhcLicenseType_SubType(IEnumerable<tblPhcLicenseType_SubType> objtblPhcLicenseType_SubType)
{
foreach (var item in objtblPhcLicenseType_SubType)
{
 _tblPhcLicenseType_SubTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPhcLicenseType_SubType(tblPhcLicenseType_SubType objtblPhcLicenseType_SubType)
{
   _tblPhcLicenseType_SubTypeRepository.Update(objtblPhcLicenseType_SubType);
   _unitOfWork.Commit();
 }
public void DeletetblPhcLicenseType_SubType(tblPhcLicenseType_SubType objtblPhcLicenseType_SubType)
{
    _tblPhcLicenseType_SubTypeRepository.Delete(objtblPhcLicenseType_SubType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPhcLicenseType_SubTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPhcLicenseType_SubTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPhcLicenseType_SubTypeRepository != null)
       {
           _tblPhcLicenseType_SubTypeRepository.Dispose();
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
 ~tblPhcLicenseType_SubTypeService()
 {
     Dispose();
 }
}
}
