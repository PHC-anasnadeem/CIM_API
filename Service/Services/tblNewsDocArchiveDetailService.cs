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
public class tblNewsDocArchiveDetailService : ItblNewsDocArchiveDetailService
{
private readonly ItblNewsDocArchiveDetailRepository _tblNewsDocArchiveDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblNewsDocArchiveDetailService(ItblNewsDocArchiveDetailRepository objtblNewsDocArchiveDetailRepository, IUnitofWork unitOfWork)
{
 _tblNewsDocArchiveDetailRepository = objtblNewsDocArchiveDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblNewsDocArchiveDetailService Members
public IEnumerable<tblNewsDocArchiveDetail> GettblNewsDocArchiveDetails()
{
 return _tblNewsDocArchiveDetailRepository.GetAll();
}
public IQueryable<tblNewsDocArchiveDetail> GettblNewsDocArchiveDetails(Expression<Func<tblNewsDocArchiveDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblNewsDocArchiveDetailRepository.GetMany(where);
}
public tblNewsDocArchiveDetail GettblNewsDocArchiveDetailById(int id)
{
 return _tblNewsDocArchiveDetailRepository.GetById(id);
}
public void InserttblNewsDocArchiveDetail(tblNewsDocArchiveDetail objtblNewsDocArchiveDetail)
{
_tblNewsDocArchiveDetailRepository.Add(objtblNewsDocArchiveDetail);
_unitOfWork.Commit();
}
public void InsertBulktblNewsDocArchiveDetail(IEnumerable<tblNewsDocArchiveDetail> objtblNewsDocArchiveDetail)
{
foreach (var item in objtblNewsDocArchiveDetail)
{
 _tblNewsDocArchiveDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblNewsDocArchiveDetail(tblNewsDocArchiveDetail objtblNewsDocArchiveDetail)
{
   _tblNewsDocArchiveDetailRepository.Update(objtblNewsDocArchiveDetail);
   _unitOfWork.Commit();
 }
public void DeletetblNewsDocArchiveDetail(tblNewsDocArchiveDetail objtblNewsDocArchiveDetail)
{
    _tblNewsDocArchiveDetailRepository.Delete(objtblNewsDocArchiveDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblNewsDocArchiveDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblNewsDocArchiveDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblNewsDocArchiveDetailRepository != null)
       {
           _tblNewsDocArchiveDetailRepository.Dispose();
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
 ~tblNewsDocArchiveDetailService()
 {
     Dispose();
 }
}
}
