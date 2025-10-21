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
public class LicenseStatuService : ILicenseStatuService
{
private readonly ILicenseStatuRepository _LicenseStatuRepository;
private readonly IUnitofWork _unitOfWork;
public LicenseStatuService(ILicenseStatuRepository objLicenseStatuRepository, IUnitofWork unitOfWork)
{
 _LicenseStatuRepository = objLicenseStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ILicenseStatuService Members
public IEnumerable<LicenseStatu> GetLicenseStatus()
{
 return _LicenseStatuRepository.GetAll();
}
public IQueryable<LicenseStatu> GetLicenseStatus(Expression<Func<LicenseStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LicenseStatuRepository.GetMany(where);
}
public LicenseStatu GetLicenseStatuById(int id)
{
 return _LicenseStatuRepository.GetById(id);
}
public void InsertLicenseStatu(LicenseStatu objLicenseStatu)
{
_LicenseStatuRepository.Add(objLicenseStatu);
_unitOfWork.Commit();
}
public void InsertBulkLicenseStatu(IEnumerable<LicenseStatu> objLicenseStatu)
{
foreach (var item in objLicenseStatu)
{
 _LicenseStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLicenseStatu(LicenseStatu objLicenseStatu)
{
   _LicenseStatuRepository.Update(objLicenseStatu);
   _unitOfWork.Commit();
 }
public void DeleteLicenseStatu(LicenseStatu objLicenseStatu)
{
    _LicenseStatuRepository.Delete(objLicenseStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LicenseStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LicenseStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LicenseStatuRepository != null)
       {
           _LicenseStatuRepository.Dispose();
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
 ~LicenseStatuService()
 {
     Dispose();
 }
}
}
