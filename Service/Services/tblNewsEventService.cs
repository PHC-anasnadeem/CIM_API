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
public class tblNewsEventService : ItblNewsEventService
{
private readonly ItblNewsEventRepository _tblNewsEventRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsEventService(ItblNewsEventRepository objtblNewsEventRepository, IUnitofWork unitOfWork)
{
 _tblNewsEventRepository = objtblNewsEventRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsEventService Members
public IEnumerable<tblNewsEvent> GettblNewsEvents()
{
 return _tblNewsEventRepository.GetAll();
}
public IQueryable<tblNewsEvent> GettblNewsEvents(Expression<Func<tblNewsEvent, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsEventRepository.GetMany(where);
}
public tblNewsEvent GettblNewsEventById(int id)
{
 return _tblNewsEventRepository.GetById(id);
}
public void InserttblNewsEvent(tblNewsEvent objtblNewsEvent)
{
_tblNewsEventRepository.Add(objtblNewsEvent);
_unitOfWork.Commit();
}
public void InsertBulktblNewsEvent(IEnumerable<tblNewsEvent> objtblNewsEvent)
{
foreach (var item in objtblNewsEvent)
{
 _tblNewsEventRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsEvent(tblNewsEvent objtblNewsEvent)
{
   _tblNewsEventRepository.Update(objtblNewsEvent);
   _unitOfWork.Commit();
 }
public void DeletetblNewsEvent(tblNewsEvent objtblNewsEvent)
{
    _tblNewsEventRepository.Delete(objtblNewsEvent);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsEventRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsEventRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsEventRepository != null)
       {
           _tblNewsEventRepository.Dispose();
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
 ~tblNewsEventService()
 {
     Dispose();
 }
}
}
