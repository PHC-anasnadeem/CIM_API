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
public class tblNewsEventsDetailService : ItblNewsEventsDetailService
{
private readonly ItblNewsEventsDetailRepository _tblNewsEventsDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsEventsDetailService(ItblNewsEventsDetailRepository objtblNewsEventsDetailRepository, IUnitofWork unitOfWork)
{
 _tblNewsEventsDetailRepository = objtblNewsEventsDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsEventsDetailService Members
public IEnumerable<tblNewsEventsDetail> GettblNewsEventsDetails()
{
 return _tblNewsEventsDetailRepository.GetAll();
}
public IQueryable<tblNewsEventsDetail> GettblNewsEventsDetails(Expression<Func<tblNewsEventsDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsEventsDetailRepository.GetMany(where);
}
public tblNewsEventsDetail GettblNewsEventsDetailById(int id)
{
 return _tblNewsEventsDetailRepository.GetById(id);
}
public void InserttblNewsEventsDetail(tblNewsEventsDetail objtblNewsEventsDetail)
{
_tblNewsEventsDetailRepository.Add(objtblNewsEventsDetail);
_unitOfWork.Commit();
}
public void InsertBulktblNewsEventsDetail(IEnumerable<tblNewsEventsDetail> objtblNewsEventsDetail)
{
foreach (var item in objtblNewsEventsDetail)
{
 _tblNewsEventsDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsEventsDetail(tblNewsEventsDetail objtblNewsEventsDetail)
{
   _tblNewsEventsDetailRepository.Update(objtblNewsEventsDetail);
   _unitOfWork.Commit();
 }
public void DeletetblNewsEventsDetail(tblNewsEventsDetail objtblNewsEventsDetail)
{
    _tblNewsEventsDetailRepository.Delete(objtblNewsEventsDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsEventsDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsEventsDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsEventsDetailRepository != null)
       {
           _tblNewsEventsDetailRepository.Dispose();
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
 ~tblNewsEventsDetailService()
 {
     Dispose();
 }
}
}
