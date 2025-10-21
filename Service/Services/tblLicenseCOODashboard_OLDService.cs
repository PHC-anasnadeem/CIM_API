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
public class tblLicenseCOODashboard_OLDService : ItblLicenseCOODashboard_OLDService
{
private readonly ItblLicenseCOODashboard_OLDRepository _tblLicenseCOODashboard_OLDRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicenseCOODashboard_OLDService(ItblLicenseCOODashboard_OLDRepository objtblLicenseCOODashboard_OLDRepository, IUnitofWork unitOfWork)
{
 _tblLicenseCOODashboard_OLDRepository = objtblLicenseCOODashboard_OLDRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicenseCOODashboard_OLDService Members
public IEnumerable<tblLicenseCOODashboard_OLD> GettblLicenseCOODashboard_OLDs()
{
 return _tblLicenseCOODashboard_OLDRepository.GetAll();
}
public IQueryable<tblLicenseCOODashboard_OLD> GettblLicenseCOODashboard_OLDs(Expression<Func<tblLicenseCOODashboard_OLD, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicenseCOODashboard_OLDRepository.GetMany(where);
}
public tblLicenseCOODashboard_OLD GettblLicenseCOODashboard_OLDById(int id)
{
 return _tblLicenseCOODashboard_OLDRepository.GetById(id);
}
public void InserttblLicenseCOODashboard_OLD(tblLicenseCOODashboard_OLD objtblLicenseCOODashboard_OLD)
{
_tblLicenseCOODashboard_OLDRepository.Add(objtblLicenseCOODashboard_OLD);
_unitOfWork.Commit();
}
public void InsertBulktblLicenseCOODashboard_OLD(IEnumerable<tblLicenseCOODashboard_OLD> objtblLicenseCOODashboard_OLD)
{
foreach (var item in objtblLicenseCOODashboard_OLD)
{
 _tblLicenseCOODashboard_OLDRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicenseCOODashboard_OLD(tblLicenseCOODashboard_OLD objtblLicenseCOODashboard_OLD)
{
   _tblLicenseCOODashboard_OLDRepository.Update(objtblLicenseCOODashboard_OLD);
   _unitOfWork.Commit();
 }
public void DeletetblLicenseCOODashboard_OLD(tblLicenseCOODashboard_OLD objtblLicenseCOODashboard_OLD)
{
    _tblLicenseCOODashboard_OLDRepository.Delete(objtblLicenseCOODashboard_OLD);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicenseCOODashboard_OLDRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicenseCOODashboard_OLDRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicenseCOODashboard_OLDRepository != null)
       {
           _tblLicenseCOODashboard_OLDRepository.Dispose();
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
 ~tblLicenseCOODashboard_OLDService()
 {
     Dispose();
 }
}
}
