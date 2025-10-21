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
public class tblLoginDetailService : ItblLoginDetailService
{
private readonly ItblLoginDetailRepository _tblLoginDetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblLoginDetailService(ItblLoginDetailRepository objtblLoginDetailRepository, IUnitofWork unitOfWork)
{
 _tblLoginDetailRepository = objtblLoginDetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLoginDetailService Members
public IEnumerable<tblLoginDetail> GettblLoginDetails()
{
 return _tblLoginDetailRepository.GetAll();
}
public IQueryable<tblLoginDetail> GettblLoginDetails(Expression<Func<tblLoginDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLoginDetailRepository.GetMany(where);
}
public tblLoginDetail GettblLoginDetailById(int id)
{
 return _tblLoginDetailRepository.GetById(id);
}
public void InserttblLoginDetail(tblLoginDetail objtblLoginDetail)
{
_tblLoginDetailRepository.Add(objtblLoginDetail);
_unitOfWork.Commit();
}
public void InsertBulktblLoginDetail(IEnumerable<tblLoginDetail> objtblLoginDetail)
{
foreach (var item in objtblLoginDetail)
{
 _tblLoginDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLoginDetail(tblLoginDetail objtblLoginDetail)
{
   _tblLoginDetailRepository.Update(objtblLoginDetail);
   _unitOfWork.Commit();
 }
public void DeletetblLoginDetail(tblLoginDetail objtblLoginDetail)
{
    _tblLoginDetailRepository.Delete(objtblLoginDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLoginDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLoginDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLoginDetailRepository != null)
       {
           _tblLoginDetailRepository.Dispose();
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
 ~tblLoginDetailService()
 {
     Dispose();
 }
}
}
