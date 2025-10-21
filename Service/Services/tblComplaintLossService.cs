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
public class tblComplaintLossService : ItblComplaintLossService
{
private readonly ItblComplaintLossRepository _tblComplaintLossRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintLossService(ItblComplaintLossRepository objtblComplaintLossRepository, IUnitofWork unitOfWork)
{
 _tblComplaintLossRepository = objtblComplaintLossRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintLossService Members
public IEnumerable<tblComplaintLoss> GettblComplaintLosss()
{
 return _tblComplaintLossRepository.GetAll();
}
public IQueryable<tblComplaintLoss> GettblComplaintLosss(Expression<Func<tblComplaintLoss, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintLossRepository.GetMany(where);
}
public tblComplaintLoss GettblComplaintLossById(int id)
{
 return _tblComplaintLossRepository.GetById(id);
}
public void InserttblComplaintLoss(tblComplaintLoss objtblComplaintLoss)
{
_tblComplaintLossRepository.Add(objtblComplaintLoss);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintLoss(IEnumerable<tblComplaintLoss> objtblComplaintLoss)
{
foreach (var item in objtblComplaintLoss)
{
 _tblComplaintLossRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintLoss(tblComplaintLoss objtblComplaintLoss)
{
   _tblComplaintLossRepository.Update(objtblComplaintLoss);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintLoss(tblComplaintLoss objtblComplaintLoss)
{
    _tblComplaintLossRepository.Delete(objtblComplaintLoss);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintLossRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintLossRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintLossRepository != null)
       {
           _tblComplaintLossRepository.Dispose();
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
 ~tblComplaintLossService()
 {
     Dispose();
 }
}
}
