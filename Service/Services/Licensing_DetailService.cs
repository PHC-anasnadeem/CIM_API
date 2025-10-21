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
public class Licensing_DetailService : ILicensing_DetailService
{
private readonly ILicensing_DetailRepository _Licensing_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public Licensing_DetailService(ILicensing_DetailRepository objLicensing_DetailRepository, IUnitofWork unitOfWork)
{
 _Licensing_DetailRepository = objLicensing_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ILicensing_DetailService Members
public IEnumerable<Licensing_Detail> GetLicensing_Details()
{
 return _Licensing_DetailRepository.GetAll();
}
public IQueryable<Licensing_Detail> GetLicensing_Details(Expression<Func<Licensing_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Licensing_DetailRepository.GetMany(where);
}
public Licensing_Detail GetLicensing_DetailById(int id)
{
 return _Licensing_DetailRepository.GetById(id);
}
public void InsertLicensing_Detail(Licensing_Detail objLicensing_Detail)
{
_Licensing_DetailRepository.Add(objLicensing_Detail);
_unitOfWork.Commit();
}
public void InsertBulkLicensing_Detail(IEnumerable<Licensing_Detail> objLicensing_Detail)
{
foreach (var item in objLicensing_Detail)
{
 _Licensing_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLicensing_Detail(Licensing_Detail objLicensing_Detail)
{
   _Licensing_DetailRepository.Update(objLicensing_Detail);
   _unitOfWork.Commit();
 }
public void DeleteLicensing_Detail(Licensing_Detail objLicensing_Detail)
{
    _Licensing_DetailRepository.Delete(objLicensing_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Licensing_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Licensing_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Licensing_DetailRepository != null)
       {
           _Licensing_DetailRepository.Dispose();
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
 ~Licensing_DetailService()
 {
     Dispose();
 }
}
}
