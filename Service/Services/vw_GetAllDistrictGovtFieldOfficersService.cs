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
public class vw_GetAllDistrictGovtFieldOfficersService : Ivw_GetAllDistrictGovtFieldOfficersService
{
private readonly Ivw_GetAllDistrictGovtFieldOfficersRepository _vw_GetAllDistrictGovtFieldOfficersRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllDistrictGovtFieldOfficersService(Ivw_GetAllDistrictGovtFieldOfficersRepository objvw_GetAllDistrictGovtFieldOfficersRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllDistrictGovtFieldOfficersRepository = objvw_GetAllDistrictGovtFieldOfficersRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllDistrictGovtFieldOfficersService Members
public IEnumerable<vw_GetAllDistrictGovtFieldOfficers> Getvw_GetAllDistrictGovtFieldOfficerss()
{
 return _vw_GetAllDistrictGovtFieldOfficersRepository.GetAll();
}
public IQueryable<vw_GetAllDistrictGovtFieldOfficers> Getvw_GetAllDistrictGovtFieldOfficerss(Expression<Func<vw_GetAllDistrictGovtFieldOfficers, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllDistrictGovtFieldOfficersRepository.GetMany(where);
}
public vw_GetAllDistrictGovtFieldOfficers Getvw_GetAllDistrictGovtFieldOfficersById(int id)
{
 return _vw_GetAllDistrictGovtFieldOfficersRepository.GetById(id);
}
public void Insertvw_GetAllDistrictGovtFieldOfficers(vw_GetAllDistrictGovtFieldOfficers objvw_GetAllDistrictGovtFieldOfficers)
{
_vw_GetAllDistrictGovtFieldOfficersRepository.Add(objvw_GetAllDistrictGovtFieldOfficers);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllDistrictGovtFieldOfficers(IEnumerable<vw_GetAllDistrictGovtFieldOfficers> objvw_GetAllDistrictGovtFieldOfficers)
{
foreach (var item in objvw_GetAllDistrictGovtFieldOfficers)
{
 _vw_GetAllDistrictGovtFieldOfficersRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllDistrictGovtFieldOfficers(vw_GetAllDistrictGovtFieldOfficers objvw_GetAllDistrictGovtFieldOfficers)
{
   _vw_GetAllDistrictGovtFieldOfficersRepository.Update(objvw_GetAllDistrictGovtFieldOfficers);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllDistrictGovtFieldOfficers(vw_GetAllDistrictGovtFieldOfficers objvw_GetAllDistrictGovtFieldOfficers)
{
    _vw_GetAllDistrictGovtFieldOfficersRepository.Delete(objvw_GetAllDistrictGovtFieldOfficers);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllDistrictGovtFieldOfficersRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllDistrictGovtFieldOfficersRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllDistrictGovtFieldOfficersRepository != null)
       {
           _vw_GetAllDistrictGovtFieldOfficersRepository.Dispose();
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
 ~vw_GetAllDistrictGovtFieldOfficersService()
 {
     Dispose();
 }
}
}
