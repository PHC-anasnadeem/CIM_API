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
public class tblPayment_DetailService : ItblPayment_DetailService
{
private readonly ItblPayment_DetailRepository _tblPayment_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public tblPayment_DetailService(ItblPayment_DetailRepository objtblPayment_DetailRepository, IUnitofWork unitOfWork)
{
 _tblPayment_DetailRepository = objtblPayment_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPayment_DetailService Members
public IEnumerable<tblPayment_Detail> GettblPayment_Details()
{
 return _tblPayment_DetailRepository.GetAll();
}
public IQueryable<tblPayment_Detail> GettblPayment_Details(Expression<Func<tblPayment_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPayment_DetailRepository.GetMany(where);
}
public tblPayment_Detail GettblPayment_DetailById(int id)
{
 return _tblPayment_DetailRepository.GetById(id);
}
public void InserttblPayment_Detail(tblPayment_Detail objtblPayment_Detail)
{
_tblPayment_DetailRepository.Add(objtblPayment_Detail);
_unitOfWork.Commit();
}
public void InsertBulktblPayment_Detail(IEnumerable<tblPayment_Detail> objtblPayment_Detail)
{
foreach (var item in objtblPayment_Detail)
{
 _tblPayment_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPayment_Detail(tblPayment_Detail objtblPayment_Detail)
{
   _tblPayment_DetailRepository.Update(objtblPayment_Detail);
   _unitOfWork.Commit();
 }
public void DeletetblPayment_Detail(tblPayment_Detail objtblPayment_Detail)
{
    _tblPayment_DetailRepository.Delete(objtblPayment_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPayment_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPayment_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPayment_DetailRepository != null)
       {
           _tblPayment_DetailRepository.Dispose();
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
 ~tblPayment_DetailService()
 {
     Dispose();
 }
}
}
