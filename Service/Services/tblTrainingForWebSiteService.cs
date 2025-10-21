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
public class tblTrainingForWebSiteService : ItblTrainingForWebSiteService
{
private readonly ItblTrainingForWebSiteRepository _tblTrainingForWebSiteRepository;
private readonly IUnitofWork _unitOfWork;
public tblTrainingForWebSiteService(ItblTrainingForWebSiteRepository objtblTrainingForWebSiteRepository, IUnitofWork unitOfWork)
{
 _tblTrainingForWebSiteRepository = objtblTrainingForWebSiteRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTrainingForWebSiteService Members
public IEnumerable<tblTrainingForWebSite> GettblTrainingForWebSites()
{
 return _tblTrainingForWebSiteRepository.GetAll();
}
public IQueryable<tblTrainingForWebSite> GettblTrainingForWebSites(Expression<Func<tblTrainingForWebSite, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTrainingForWebSiteRepository.GetMany(where);
}
public tblTrainingForWebSite GettblTrainingForWebSiteById(int id)
{
 return _tblTrainingForWebSiteRepository.GetById(id);
}
public void InserttblTrainingForWebSite(tblTrainingForWebSite objtblTrainingForWebSite)
{
_tblTrainingForWebSiteRepository.Add(objtblTrainingForWebSite);
_unitOfWork.Commit();
}
public void InsertBulktblTrainingForWebSite(IEnumerable<tblTrainingForWebSite> objtblTrainingForWebSite)
{
foreach (var item in objtblTrainingForWebSite)
{
 _tblTrainingForWebSiteRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTrainingForWebSite(tblTrainingForWebSite objtblTrainingForWebSite)
{
   _tblTrainingForWebSiteRepository.Update(objtblTrainingForWebSite);
   _unitOfWork.Commit();
 }
public void DeletetblTrainingForWebSite(tblTrainingForWebSite objtblTrainingForWebSite)
{
    _tblTrainingForWebSiteRepository.Delete(objtblTrainingForWebSite);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTrainingForWebSiteRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTrainingForWebSiteRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTrainingForWebSiteRepository != null)
       {
           _tblTrainingForWebSiteRepository.Dispose();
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
 ~tblTrainingForWebSiteService()
 {
     Dispose();
 }
}
}
