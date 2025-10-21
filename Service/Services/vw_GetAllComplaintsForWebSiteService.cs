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
public class vw_GetAllComplaintsForWebSiteService : Ivw_GetAllComplaintsForWebSiteService
{
private readonly Ivw_GetAllComplaintsForWebSiteRepository _vw_GetAllComplaintsForWebSiteRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllComplaintsForWebSiteService(Ivw_GetAllComplaintsForWebSiteRepository objvw_GetAllComplaintsForWebSiteRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllComplaintsForWebSiteRepository = objvw_GetAllComplaintsForWebSiteRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllComplaintsForWebSiteService Members
public IEnumerable<vw_GetAllComplaintsForWebSite> Getvw_GetAllComplaintsForWebSites()
{
 return _vw_GetAllComplaintsForWebSiteRepository.GetAll();
}
public IQueryable<vw_GetAllComplaintsForWebSite> Getvw_GetAllComplaintsForWebSites(Expression<Func<vw_GetAllComplaintsForWebSite, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllComplaintsForWebSiteRepository.GetMany(where);
}
public vw_GetAllComplaintsForWebSite Getvw_GetAllComplaintsForWebSiteById(int id)
{
 return _vw_GetAllComplaintsForWebSiteRepository.GetById(id);
}
public void Insertvw_GetAllComplaintsForWebSite(vw_GetAllComplaintsForWebSite objvw_GetAllComplaintsForWebSite)
{
_vw_GetAllComplaintsForWebSiteRepository.Add(objvw_GetAllComplaintsForWebSite);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllComplaintsForWebSite(IEnumerable<vw_GetAllComplaintsForWebSite> objvw_GetAllComplaintsForWebSite)
{
foreach (var item in objvw_GetAllComplaintsForWebSite)
{
 _vw_GetAllComplaintsForWebSiteRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllComplaintsForWebSite(vw_GetAllComplaintsForWebSite objvw_GetAllComplaintsForWebSite)
{
   _vw_GetAllComplaintsForWebSiteRepository.Update(objvw_GetAllComplaintsForWebSite);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllComplaintsForWebSite(vw_GetAllComplaintsForWebSite objvw_GetAllComplaintsForWebSite)
{
    _vw_GetAllComplaintsForWebSiteRepository.Delete(objvw_GetAllComplaintsForWebSite);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllComplaintsForWebSiteRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllComplaintsForWebSiteRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllComplaintsForWebSiteRepository != null)
       {
           _vw_GetAllComplaintsForWebSiteRepository.Dispose();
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
 ~vw_GetAllComplaintsForWebSiteService()
 {
     Dispose();
 }
}
}
