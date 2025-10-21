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
public class vw_GetPatientComplaintForLAPService : Ivw_GetPatientComplaintForLAPService
{
private readonly Ivw_GetPatientComplaintForLAPRepository _vw_GetPatientComplaintForLAPRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetPatientComplaintForLAPService(Ivw_GetPatientComplaintForLAPRepository objvw_GetPatientComplaintForLAPRepository, IUnitofWork unitOfWork)
{
 _vw_GetPatientComplaintForLAPRepository = objvw_GetPatientComplaintForLAPRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetPatientComplaintForLAPService Members
public IEnumerable<vw_GetPatientComplaintForLAP> Getvw_GetPatientComplaintForLAPs()
{
 return _vw_GetPatientComplaintForLAPRepository.GetAll();
}
public IQueryable<vw_GetPatientComplaintForLAP> Getvw_GetPatientComplaintForLAPs(Expression<Func<vw_GetPatientComplaintForLAP, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetPatientComplaintForLAPRepository.GetMany(where);
}
public vw_GetPatientComplaintForLAP Getvw_GetPatientComplaintForLAPById(int id)
{
 return _vw_GetPatientComplaintForLAPRepository.GetById(id);
}
public void Insertvw_GetPatientComplaintForLAP(vw_GetPatientComplaintForLAP objvw_GetPatientComplaintForLAP)
{
_vw_GetPatientComplaintForLAPRepository.Add(objvw_GetPatientComplaintForLAP);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetPatientComplaintForLAP(IEnumerable<vw_GetPatientComplaintForLAP> objvw_GetPatientComplaintForLAP)
{
foreach (var item in objvw_GetPatientComplaintForLAP)
{
 _vw_GetPatientComplaintForLAPRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetPatientComplaintForLAP(vw_GetPatientComplaintForLAP objvw_GetPatientComplaintForLAP)
{
   _vw_GetPatientComplaintForLAPRepository.Update(objvw_GetPatientComplaintForLAP);
   _unitOfWork.Commit();
 }
public void Deletevw_GetPatientComplaintForLAP(vw_GetPatientComplaintForLAP objvw_GetPatientComplaintForLAP)
{
    _vw_GetPatientComplaintForLAPRepository.Delete(objvw_GetPatientComplaintForLAP);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetPatientComplaintForLAPRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetPatientComplaintForLAPRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetPatientComplaintForLAPRepository != null)
       {
           _vw_GetPatientComplaintForLAPRepository.Dispose();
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
 ~vw_GetPatientComplaintForLAPService()
 {
     Dispose();
 }
}
}
