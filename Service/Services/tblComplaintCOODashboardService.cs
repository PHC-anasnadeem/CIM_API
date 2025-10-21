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
public class tblComplaintCOODashboardService : ItblComplaintCOODashboardService
{
private readonly ItblComplaintCOODashboardRepository _tblComplaintCOODashboardRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintCOODashboardService(ItblComplaintCOODashboardRepository objtblComplaintCOODashboardRepository, IUnitofWork unitOfWork)
{
 _tblComplaintCOODashboardRepository = objtblComplaintCOODashboardRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintCOODashboardService Members
public IEnumerable<tblComplaintCOODashboard> GettblComplaintCOODashboards()
{
 return _tblComplaintCOODashboardRepository.GetAll();
}
public IQueryable<tblComplaintCOODashboard> GettblComplaintCOODashboards(Expression<Func<tblComplaintCOODashboard, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintCOODashboardRepository.GetMany(where);
}
public tblComplaintCOODashboard GettblComplaintCOODashboardById(int id)
{
 return _tblComplaintCOODashboardRepository.GetById(id);
}
public void InserttblComplaintCOODashboard(tblComplaintCOODashboard objtblComplaintCOODashboard)
{
_tblComplaintCOODashboardRepository.Add(objtblComplaintCOODashboard);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintCOODashboard(IEnumerable<tblComplaintCOODashboard> objtblComplaintCOODashboard)
{
foreach (var item in objtblComplaintCOODashboard)
{
 _tblComplaintCOODashboardRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintCOODashboard(tblComplaintCOODashboard objtblComplaintCOODashboard)
{
   _tblComplaintCOODashboardRepository.Update(objtblComplaintCOODashboard);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintCOODashboard(tblComplaintCOODashboard objtblComplaintCOODashboard)
{
    _tblComplaintCOODashboardRepository.Delete(objtblComplaintCOODashboard);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintCOODashboardRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintCOODashboardRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintCOODashboardRepository != null)
       {
           _tblComplaintCOODashboardRepository.Dispose();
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
 ~tblComplaintCOODashboardService()
 {
     Dispose();
 }
}
}
