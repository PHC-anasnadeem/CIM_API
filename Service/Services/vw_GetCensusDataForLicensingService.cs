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
public class vw_GetCensusDataForLicensingService : Ivw_GetCensusDataForLicensingService
{
private readonly Ivw_GetCensusDataForLicensingRepository _vw_GetCensusDataForLicensingRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusDataForLicensingService(Ivw_GetCensusDataForLicensingRepository objvw_GetCensusDataForLicensingRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensusDataForLicensingRepository = objvw_GetCensusDataForLicensingRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusDataForLicensingService Members
public IEnumerable<vw_GetCensusDataForLicensing> Getvw_GetCensusDataForLicensings()
{
 return _vw_GetCensusDataForLicensingRepository.GetAll();
}
public IQueryable<vw_GetCensusDataForLicensing> Getvw_GetCensusDataForLicensings(Expression<Func<vw_GetCensusDataForLicensing, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusDataForLicensingRepository.GetMany(where);
}
public vw_GetCensusDataForLicensing Getvw_GetCensusDataForLicensingById(int id)
{
 return _vw_GetCensusDataForLicensingRepository.GetById(id);
}
public void Insertvw_GetCensusDataForLicensing(vw_GetCensusDataForLicensing objvw_GetCensusDataForLicensing)
{
_vw_GetCensusDataForLicensingRepository.Add(objvw_GetCensusDataForLicensing);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusDataForLicensing(IEnumerable<vw_GetCensusDataForLicensing> objvw_GetCensusDataForLicensing)
{
foreach (var item in objvw_GetCensusDataForLicensing)
{
 _vw_GetCensusDataForLicensingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusDataForLicensing(vw_GetCensusDataForLicensing objvw_GetCensusDataForLicensing)
{
   _vw_GetCensusDataForLicensingRepository.Update(objvw_GetCensusDataForLicensing);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusDataForLicensing(vw_GetCensusDataForLicensing objvw_GetCensusDataForLicensing)
{
    _vw_GetCensusDataForLicensingRepository.Delete(objvw_GetCensusDataForLicensing);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusDataForLicensingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusDataForLicensingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusDataForLicensingRepository != null)
       {
           _vw_GetCensusDataForLicensingRepository.Dispose();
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
 ~vw_GetCensusDataForLicensingService()
 {
     Dispose();
 }
}
}
