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
public class vw_LicensingFieldVisitsService : Ivw_LicensingFieldVisitsService
{
private readonly Ivw_LicensingFieldVisitsRepository _vw_LicensingFieldVisitsRepository;
private readonly IUnitofWork _unitOfWork;
public vw_LicensingFieldVisitsService(Ivw_LicensingFieldVisitsRepository objvw_LicensingFieldVisitsRepository, IUnitofWork unitOfWork)
{
 _vw_LicensingFieldVisitsRepository = objvw_LicensingFieldVisitsRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_LicensingFieldVisitsService Members
public IEnumerable<vw_LicensingFieldVisits> Getvw_LicensingFieldVisitss()
{
 return _vw_LicensingFieldVisitsRepository.GetAll();
}
public IQueryable<vw_LicensingFieldVisits> Getvw_LicensingFieldVisitss(Expression<Func<vw_LicensingFieldVisits, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_LicensingFieldVisitsRepository.GetMany(where);
}
public vw_LicensingFieldVisits Getvw_LicensingFieldVisitsById(int id)
{
 return _vw_LicensingFieldVisitsRepository.GetById(id);
}
public void Insertvw_LicensingFieldVisits(vw_LicensingFieldVisits objvw_LicensingFieldVisits)
{
_vw_LicensingFieldVisitsRepository.Add(objvw_LicensingFieldVisits);
_unitOfWork.Commit();
}
public void InsertBulkvw_LicensingFieldVisits(IEnumerable<vw_LicensingFieldVisits> objvw_LicensingFieldVisits)
{
foreach (var item in objvw_LicensingFieldVisits)
{
 _vw_LicensingFieldVisitsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_LicensingFieldVisits(vw_LicensingFieldVisits objvw_LicensingFieldVisits)
{
   _vw_LicensingFieldVisitsRepository.Update(objvw_LicensingFieldVisits);
   _unitOfWork.Commit();
 }
public void Deletevw_LicensingFieldVisits(vw_LicensingFieldVisits objvw_LicensingFieldVisits)
{
    _vw_LicensingFieldVisitsRepository.Delete(objvw_LicensingFieldVisits);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_LicensingFieldVisitsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_LicensingFieldVisitsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_LicensingFieldVisitsRepository != null)
       {
           _vw_LicensingFieldVisitsRepository.Dispose();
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
 ~vw_LicensingFieldVisitsService()
 {
     Dispose();
 }
}
}
