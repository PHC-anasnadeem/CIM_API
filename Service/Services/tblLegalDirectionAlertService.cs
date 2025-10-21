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
public class tblLegalDirectionAlertService : ItblLegalDirectionAlertService
{
private readonly ItblLegalDirectionAlertRepository _tblLegalDirectionAlertRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalDirectionAlertService(ItblLegalDirectionAlertRepository objtblLegalDirectionAlertRepository, IUnitofWork unitOfWork)
{
 _tblLegalDirectionAlertRepository = objtblLegalDirectionAlertRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalDirectionAlertService Members
public IEnumerable<tblLegalDirectionAlert> GettblLegalDirectionAlerts()
{
 return _tblLegalDirectionAlertRepository.GetAll();
}
public IQueryable<tblLegalDirectionAlert> GettblLegalDirectionAlerts(Expression<Func<tblLegalDirectionAlert, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalDirectionAlertRepository.GetMany(where);
}
public tblLegalDirectionAlert GettblLegalDirectionAlertById(int id)
{
 return _tblLegalDirectionAlertRepository.GetById(id);
}
public void InserttblLegalDirectionAlert(tblLegalDirectionAlert objtblLegalDirectionAlert)
{
_tblLegalDirectionAlertRepository.Add(objtblLegalDirectionAlert);
_unitOfWork.Commit();
}
public void InsertBulktblLegalDirectionAlert(IEnumerable<tblLegalDirectionAlert> objtblLegalDirectionAlert)
{
foreach (var item in objtblLegalDirectionAlert)
{
 _tblLegalDirectionAlertRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalDirectionAlert(tblLegalDirectionAlert objtblLegalDirectionAlert)
{
   _tblLegalDirectionAlertRepository.Update(objtblLegalDirectionAlert);
   _unitOfWork.Commit();
 }
public void DeletetblLegalDirectionAlert(tblLegalDirectionAlert objtblLegalDirectionAlert)
{
    _tblLegalDirectionAlertRepository.Delete(objtblLegalDirectionAlert);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalDirectionAlertRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalDirectionAlertRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalDirectionAlertRepository != null)
       {
           _tblLegalDirectionAlertRepository.Dispose();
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
 ~tblLegalDirectionAlertService()
 {
     Dispose();
 }
}
}
