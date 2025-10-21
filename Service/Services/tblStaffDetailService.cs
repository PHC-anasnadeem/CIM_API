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
public class tblStaffDetailService : ItblStaffDetailService
{
private readonly ItblStaffDetailRepository _tblStaffDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblStaffDetailService(ItblStaffDetailRepository objtblStaffDetailRepository, IUnitofWork unitOfWork)
{
 _tblStaffDetailRepository = objtblStaffDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStaffDetailService Members
public IEnumerable<tblStaffDetail> GettblStaffDetails()
{
 return _tblStaffDetailRepository.GetAll();
}
public IQueryable<tblStaffDetail> GettblStaffDetails(Expression<Func<tblStaffDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStaffDetailRepository.GetMany(where);
}
public tblStaffDetail GettblStaffDetailById(int id)
{
 return _tblStaffDetailRepository.GetById(id);
}
public void InserttblStaffDetail(tblStaffDetail objtblStaffDetail)
{
_tblStaffDetailRepository.Add(objtblStaffDetail);
_unitOfWork.Commit();
}
public void InsertBulktblStaffDetail(IEnumerable<tblStaffDetail> objtblStaffDetail)
{
foreach (var item in objtblStaffDetail)
{
 _tblStaffDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStaffDetail(tblStaffDetail objtblStaffDetail)
{
   _tblStaffDetailRepository.Update(objtblStaffDetail);
   _unitOfWork.Commit();
 }
public void DeletetblStaffDetail(tblStaffDetail objtblStaffDetail)
{
    _tblStaffDetailRepository.Delete(objtblStaffDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStaffDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStaffDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStaffDetailRepository != null)
       {
           _tblStaffDetailRepository.Dispose();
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
 ~tblStaffDetailService()
 {
     Dispose();
 }
}
}
