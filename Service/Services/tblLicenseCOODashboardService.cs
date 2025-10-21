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
public class tblLicenseCOODashboardService : ItblLicenseCOODashboardService
{
private readonly ItblLicenseCOODashboardRepository _tblLicenseCOODashboardRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicenseCOODashboardService(ItblLicenseCOODashboardRepository objtblLicenseCOODashboardRepository, IUnitofWork unitOfWork)
{
 _tblLicenseCOODashboardRepository = objtblLicenseCOODashboardRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicenseCOODashboardService Members
public IEnumerable<tblLicenseCOODashboard> GettblLicenseCOODashboards()
{
 return _tblLicenseCOODashboardRepository.GetAll();
}
public IQueryable<tblLicenseCOODashboard> GettblLicenseCOODashboards(Expression<Func<tblLicenseCOODashboard, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicenseCOODashboardRepository.GetMany(where);
}
public tblLicenseCOODashboard GettblLicenseCOODashboardById(int id)
{
 return _tblLicenseCOODashboardRepository.GetById(id);
}
public void InserttblLicenseCOODashboard(tblLicenseCOODashboard objtblLicenseCOODashboard)
{
_tblLicenseCOODashboardRepository.Add(objtblLicenseCOODashboard);
_unitOfWork.Commit();
}
public void InsertBulktblLicenseCOODashboard(IEnumerable<tblLicenseCOODashboard> objtblLicenseCOODashboard)
{
foreach (var item in objtblLicenseCOODashboard)
{
 _tblLicenseCOODashboardRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicenseCOODashboard(tblLicenseCOODashboard objtblLicenseCOODashboard)
{
   _tblLicenseCOODashboardRepository.Update(objtblLicenseCOODashboard);
   _unitOfWork.Commit();
 }
public void DeletetblLicenseCOODashboard(tblLicenseCOODashboard objtblLicenseCOODashboard)
{
    _tblLicenseCOODashboardRepository.Delete(objtblLicenseCOODashboard);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicenseCOODashboardRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicenseCOODashboardRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicenseCOODashboardRepository != null)
       {
           _tblLicenseCOODashboardRepository.Dispose();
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
 ~tblLicenseCOODashboardService()
 {
     Dispose();
 }
}
}
