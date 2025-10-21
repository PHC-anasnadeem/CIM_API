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
public class tblLicensingAlertService : ItblLicensingAlertService
{
private readonly ItblLicensingAlertRepository _tblLicensingAlertRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensingAlertService(ItblLicensingAlertRepository objtblLicensingAlertRepository, IUnitofWork unitOfWork)
{
 _tblLicensingAlertRepository = objtblLicensingAlertRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensingAlertService Members
public IEnumerable<tblLicensingAlert> GettblLicensingAlerts()
{
 return _tblLicensingAlertRepository.GetAll();
}
public IQueryable<tblLicensingAlert> GettblLicensingAlerts(Expression<Func<tblLicensingAlert, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensingAlertRepository.GetMany(where);
}
public tblLicensingAlert GettblLicensingAlertById(int id)
{
 return _tblLicensingAlertRepository.GetById(id);
}
public void InserttblLicensingAlert(tblLicensingAlert objtblLicensingAlert)
{
_tblLicensingAlertRepository.Add(objtblLicensingAlert);
_unitOfWork.Commit();
}
public void InsertBulktblLicensingAlert(IEnumerable<tblLicensingAlert> objtblLicensingAlert)
{
foreach (var item in objtblLicensingAlert)
{
 _tblLicensingAlertRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensingAlert(tblLicensingAlert objtblLicensingAlert)
{
   _tblLicensingAlertRepository.Update(objtblLicensingAlert);
   _unitOfWork.Commit();
 }
public void DeletetblLicensingAlert(tblLicensingAlert objtblLicensingAlert)
{
    _tblLicensingAlertRepository.Delete(objtblLicensingAlert);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensingAlertRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensingAlertRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensingAlertRepository != null)
       {
           _tblLicensingAlertRepository.Dispose();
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
 ~tblLicensingAlertService()
 {
     Dispose();
 }
}
}
