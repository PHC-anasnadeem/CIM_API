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
public class tblStatusOfComplaintsForWebSiteService : ItblStatusOfComplaintsForWebSiteService
{
private readonly ItblStatusOfComplaintsForWebSiteRepository _tblStatusOfComplaintsForWebSiteRepository;
private readonly IUnitofWork _unitOfWork;
public tblStatusOfComplaintsForWebSiteService(ItblStatusOfComplaintsForWebSiteRepository objtblStatusOfComplaintsForWebSiteRepository, IUnitofWork unitOfWork)
{
 _tblStatusOfComplaintsForWebSiteRepository = objtblStatusOfComplaintsForWebSiteRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStatusOfComplaintsForWebSiteService Members
public IEnumerable<tblStatusOfComplaintsForWebSite> GettblStatusOfComplaintsForWebSites()
{
 return _tblStatusOfComplaintsForWebSiteRepository.GetAll();
}
public IQueryable<tblStatusOfComplaintsForWebSite> GettblStatusOfComplaintsForWebSites(Expression<Func<tblStatusOfComplaintsForWebSite, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStatusOfComplaintsForWebSiteRepository.GetMany(where);
}
public tblStatusOfComplaintsForWebSite GettblStatusOfComplaintsForWebSiteById(int id)
{
 return _tblStatusOfComplaintsForWebSiteRepository.GetById(id);
}
public void InserttblStatusOfComplaintsForWebSite(tblStatusOfComplaintsForWebSite objtblStatusOfComplaintsForWebSite)
{
_tblStatusOfComplaintsForWebSiteRepository.Add(objtblStatusOfComplaintsForWebSite);
_unitOfWork.Commit();
}
public void InsertBulktblStatusOfComplaintsForWebSite(IEnumerable<tblStatusOfComplaintsForWebSite> objtblStatusOfComplaintsForWebSite)
{
foreach (var item in objtblStatusOfComplaintsForWebSite)
{
 _tblStatusOfComplaintsForWebSiteRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStatusOfComplaintsForWebSite(tblStatusOfComplaintsForWebSite objtblStatusOfComplaintsForWebSite)
{
   _tblStatusOfComplaintsForWebSiteRepository.Update(objtblStatusOfComplaintsForWebSite);
   _unitOfWork.Commit();
 }
public void DeletetblStatusOfComplaintsForWebSite(tblStatusOfComplaintsForWebSite objtblStatusOfComplaintsForWebSite)
{
    _tblStatusOfComplaintsForWebSiteRepository.Delete(objtblStatusOfComplaintsForWebSite);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStatusOfComplaintsForWebSiteRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStatusOfComplaintsForWebSiteRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStatusOfComplaintsForWebSiteRepository != null)
       {
           _tblStatusOfComplaintsForWebSiteRepository.Dispose();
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
 ~tblStatusOfComplaintsForWebSiteService()
 {
     Dispose();
 }
}
}
