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
public class tblMobileUser_DistrictService : ItblMobileUser_DistrictService
{
private readonly ItblMobileUser_DistrictRepository _tblMobileUser_DistrictRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileUser_DistrictService(ItblMobileUser_DistrictRepository objtblMobileUser_DistrictRepository, IUnitofWork unitOfWork)
{
 _tblMobileUser_DistrictRepository = objtblMobileUser_DistrictRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileUser_DistrictService Members
public IEnumerable<tblMobileUser_District> GettblMobileUser_Districts()
{
 return _tblMobileUser_DistrictRepository.GetAll();
}
public IQueryable<tblMobileUser_District> GettblMobileUser_Districts(Expression<Func<tblMobileUser_District, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileUser_DistrictRepository.GetMany(where);
}
public tblMobileUser_District GettblMobileUser_DistrictById(int id)
{
 return _tblMobileUser_DistrictRepository.GetById(id);
}
public void InserttblMobileUser_District(tblMobileUser_District objtblMobileUser_District)
{
_tblMobileUser_DistrictRepository.Add(objtblMobileUser_District);
_unitOfWork.Commit();
}
public void InsertBulktblMobileUser_District(IEnumerable<tblMobileUser_District> objtblMobileUser_District)
{
foreach (var item in objtblMobileUser_District)
{
 _tblMobileUser_DistrictRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileUser_District(tblMobileUser_District objtblMobileUser_District)
{
   _tblMobileUser_DistrictRepository.Update(objtblMobileUser_District);
   _unitOfWork.Commit();
 }
public void DeletetblMobileUser_District(tblMobileUser_District objtblMobileUser_District)
{
    _tblMobileUser_DistrictRepository.Delete(objtblMobileUser_District);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileUser_DistrictRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileUser_DistrictRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileUser_DistrictRepository != null)
       {
           _tblMobileUser_DistrictRepository.Dispose();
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
 ~tblMobileUser_DistrictService()
 {
     Dispose();
 }
}
}
