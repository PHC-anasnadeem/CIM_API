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
public class tblJobChallanUpload_DetailService : ItblJobChallanUpload_DetailService
{
private readonly ItblJobChallanUpload_DetailRepository _tblJobChallanUpload_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobChallanUpload_DetailService(ItblJobChallanUpload_DetailRepository objtblJobChallanUpload_DetailRepository, IUnitofWork unitOfWork)
{
 _tblJobChallanUpload_DetailRepository = objtblJobChallanUpload_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobChallanUpload_DetailService Members
public IEnumerable<tblJobChallanUpload_Detail> GettblJobChallanUpload_Details()
{
 return _tblJobChallanUpload_DetailRepository.GetAll();
}
public IQueryable<tblJobChallanUpload_Detail> GettblJobChallanUpload_Details(Expression<Func<tblJobChallanUpload_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobChallanUpload_DetailRepository.GetMany(where);
}
public tblJobChallanUpload_Detail GettblJobChallanUpload_DetailById(int id)
{
 return _tblJobChallanUpload_DetailRepository.GetById(id);
}
public void InserttblJobChallanUpload_Detail(tblJobChallanUpload_Detail objtblJobChallanUpload_Detail)
{
_tblJobChallanUpload_DetailRepository.Add(objtblJobChallanUpload_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblJobChallanUpload_Detail(IEnumerable<tblJobChallanUpload_Detail> objtblJobChallanUpload_Detail)
{
foreach (var item in objtblJobChallanUpload_Detail)
{
 _tblJobChallanUpload_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJobChallanUpload_Detail(tblJobChallanUpload_Detail objtblJobChallanUpload_Detail)
{
   _tblJobChallanUpload_DetailRepository.Update(objtblJobChallanUpload_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblJobChallanUpload_Detail(tblJobChallanUpload_Detail objtblJobChallanUpload_Detail)
{
    _tblJobChallanUpload_DetailRepository.Delete(objtblJobChallanUpload_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobChallanUpload_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobChallanUpload_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobChallanUpload_DetailRepository != null)
       {
           _tblJobChallanUpload_DetailRepository.Dispose();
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
 ~tblJobChallanUpload_DetailService()
 {
     Dispose();
 }
}
}
