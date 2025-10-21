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
public class vw_GellAllComplaints_forLicensingService : Ivw_GellAllComplaints_forLicensingService
{
private readonly Ivw_GellAllComplaints_forLicensingRepository _vw_GellAllComplaints_forLicensingRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GellAllComplaints_forLicensingService(Ivw_GellAllComplaints_forLicensingRepository objvw_GellAllComplaints_forLicensingRepository, IUnitofWork unitOfWork)
{
 _vw_GellAllComplaints_forLicensingRepository = objvw_GellAllComplaints_forLicensingRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GellAllComplaints_forLicensingService Members
public IEnumerable<vw_GellAllComplaints_forLicensing> Getvw_GellAllComplaints_forLicensings()
{
 return _vw_GellAllComplaints_forLicensingRepository.GetAll();
}
public IQueryable<vw_GellAllComplaints_forLicensing> Getvw_GellAllComplaints_forLicensings(Expression<Func<vw_GellAllComplaints_forLicensing, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GellAllComplaints_forLicensingRepository.GetMany(where);
}
public vw_GellAllComplaints_forLicensing Getvw_GellAllComplaints_forLicensingById(int id)
{
 return _vw_GellAllComplaints_forLicensingRepository.GetById(id);
}
public void Insertvw_GellAllComplaints_forLicensing(vw_GellAllComplaints_forLicensing objvw_GellAllComplaints_forLicensing)
{
_vw_GellAllComplaints_forLicensingRepository.Add(objvw_GellAllComplaints_forLicensing);
_unitOfWork.Commit();
}
public void InsertBulkvw_GellAllComplaints_forLicensing(IEnumerable<vw_GellAllComplaints_forLicensing> objvw_GellAllComplaints_forLicensing)
{
foreach (var item in objvw_GellAllComplaints_forLicensing)
{
 _vw_GellAllComplaints_forLicensingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GellAllComplaints_forLicensing(vw_GellAllComplaints_forLicensing objvw_GellAllComplaints_forLicensing)
{
   _vw_GellAllComplaints_forLicensingRepository.Update(objvw_GellAllComplaints_forLicensing);
   _unitOfWork.Commit();
 }
public void Deletevw_GellAllComplaints_forLicensing(vw_GellAllComplaints_forLicensing objvw_GellAllComplaints_forLicensing)
{
    _vw_GellAllComplaints_forLicensingRepository.Delete(objvw_GellAllComplaints_forLicensing);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GellAllComplaints_forLicensingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GellAllComplaints_forLicensingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GellAllComplaints_forLicensingRepository != null)
       {
           _vw_GellAllComplaints_forLicensingRepository.Dispose();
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
 ~vw_GellAllComplaints_forLicensingService()
 {
     Dispose();
 }
}
}
