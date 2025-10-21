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
public class tblNewsEventsMonthService : ItblNewsEventsMonthService
{
private readonly ItblNewsEventsMonthRepository _tblNewsEventsMonthRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsEventsMonthService(ItblNewsEventsMonthRepository objtblNewsEventsMonthRepository, IUnitofWork unitOfWork)
{
 _tblNewsEventsMonthRepository = objtblNewsEventsMonthRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsEventsMonthService Members
public IEnumerable<tblNewsEventsMonth> GettblNewsEventsMonths()
{
 return _tblNewsEventsMonthRepository.GetAll();
}
public IQueryable<tblNewsEventsMonth> GettblNewsEventsMonths(Expression<Func<tblNewsEventsMonth, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsEventsMonthRepository.GetMany(where);
}
public tblNewsEventsMonth GettblNewsEventsMonthById(int id)
{
 return _tblNewsEventsMonthRepository.GetById(id);
}
public void InserttblNewsEventsMonth(tblNewsEventsMonth objtblNewsEventsMonth)
{
_tblNewsEventsMonthRepository.Add(objtblNewsEventsMonth);
_unitOfWork.Commit();
}
public void InsertBulktblNewsEventsMonth(IEnumerable<tblNewsEventsMonth> objtblNewsEventsMonth)
{
foreach (var item in objtblNewsEventsMonth)
{
 _tblNewsEventsMonthRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsEventsMonth(tblNewsEventsMonth objtblNewsEventsMonth)
{
   _tblNewsEventsMonthRepository.Update(objtblNewsEventsMonth);
   _unitOfWork.Commit();
 }
public void DeletetblNewsEventsMonth(tblNewsEventsMonth objtblNewsEventsMonth)
{
    _tblNewsEventsMonthRepository.Delete(objtblNewsEventsMonth);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsEventsMonthRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsEventsMonthRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsEventsMonthRepository != null)
       {
           _tblNewsEventsMonthRepository.Dispose();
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
 ~tblNewsEventsMonthService()
 {
     Dispose();
 }
}
}
