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
public class tblWebSiteMarqueeService : ItblWebSiteMarqueeService
{
private readonly ItblWebSiteMarqueeRepository _tblWebSiteMarqueeRepository;
private readonly IUnitofWork _unitOfWork;
public tblWebSiteMarqueeService(ItblWebSiteMarqueeRepository objtblWebSiteMarqueeRepository, IUnitofWork unitOfWork)
{
 _tblWebSiteMarqueeRepository = objtblWebSiteMarqueeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblWebSiteMarqueeService Members
public IEnumerable<tblWebSiteMarquee> GettblWebSiteMarquees()
{
 return _tblWebSiteMarqueeRepository.GetAll();
}
public IQueryable<tblWebSiteMarquee> GettblWebSiteMarquees(Expression<Func<tblWebSiteMarquee, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblWebSiteMarqueeRepository.GetMany(where);
}
public tblWebSiteMarquee GettblWebSiteMarqueeById(int id)
{
 return _tblWebSiteMarqueeRepository.GetById(id);
}
public void InserttblWebSiteMarquee(tblWebSiteMarquee objtblWebSiteMarquee)
{
_tblWebSiteMarqueeRepository.Add(objtblWebSiteMarquee);
_unitOfWork.Commit();
}
public void InsertBulktblWebSiteMarquee(IEnumerable<tblWebSiteMarquee> objtblWebSiteMarquee)
{
foreach (var item in objtblWebSiteMarquee)
{
 _tblWebSiteMarqueeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblWebSiteMarquee(tblWebSiteMarquee objtblWebSiteMarquee)
{
   _tblWebSiteMarqueeRepository.Update(objtblWebSiteMarquee);
   _unitOfWork.Commit();
 }
public void DeletetblWebSiteMarquee(tblWebSiteMarquee objtblWebSiteMarquee)
{
    _tblWebSiteMarqueeRepository.Delete(objtblWebSiteMarquee);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblWebSiteMarqueeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblWebSiteMarqueeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblWebSiteMarqueeRepository != null)
       {
           _tblWebSiteMarqueeRepository.Dispose();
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
 ~tblWebSiteMarqueeService()
 {
     Dispose();
 }
}
}
