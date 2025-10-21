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
public class tblLegalCOODashboardService : ItblLegalCOODashboardService
{
private readonly ItblLegalCOODashboardRepository _tblLegalCOODashboardRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegalCOODashboardService(ItblLegalCOODashboardRepository objtblLegalCOODashboardRepository, IUnitofWork unitOfWork)
{
 _tblLegalCOODashboardRepository = objtblLegalCOODashboardRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegalCOODashboardService Members
public IEnumerable<tblLegalCOODashboard> GettblLegalCOODashboards()
{
 return _tblLegalCOODashboardRepository.GetAll();
}
public IQueryable<tblLegalCOODashboard> GettblLegalCOODashboards(Expression<Func<tblLegalCOODashboard, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegalCOODashboardRepository.GetMany(where);
}
public tblLegalCOODashboard GettblLegalCOODashboardById(int id)
{
 return _tblLegalCOODashboardRepository.GetById(id);
}
public void InserttblLegalCOODashboard(tblLegalCOODashboard objtblLegalCOODashboard)
{
_tblLegalCOODashboardRepository.Add(objtblLegalCOODashboard);
_unitOfWork.Commit();
}
public void InsertBulktblLegalCOODashboard(IEnumerable<tblLegalCOODashboard> objtblLegalCOODashboard)
{
foreach (var item in objtblLegalCOODashboard)
{
 _tblLegalCOODashboardRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegalCOODashboard(tblLegalCOODashboard objtblLegalCOODashboard)
{
   _tblLegalCOODashboardRepository.Update(objtblLegalCOODashboard);
   _unitOfWork.Commit();
 }
public void DeletetblLegalCOODashboard(tblLegalCOODashboard objtblLegalCOODashboard)
{
    _tblLegalCOODashboardRepository.Delete(objtblLegalCOODashboard);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegalCOODashboardRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegalCOODashboardRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegalCOODashboardRepository != null)
       {
           _tblLegalCOODashboardRepository.Dispose();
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
 ~tblLegalCOODashboardService()
 {
     Dispose();
 }
}
}
