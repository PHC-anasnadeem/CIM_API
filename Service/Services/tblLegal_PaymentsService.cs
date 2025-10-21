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
public class tblLegal_PaymentsService : ItblLegal_PaymentsService
{
private readonly ItblLegal_PaymentsRepository _tblLegal_PaymentsRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegal_PaymentsService(ItblLegal_PaymentsRepository objtblLegal_PaymentsRepository, IUnitofWork unitOfWork)
{
 _tblLegal_PaymentsRepository = objtblLegal_PaymentsRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegal_PaymentsService Members
public IEnumerable<tblLegal_Payments> GettblLegal_Paymentss()
{
 return _tblLegal_PaymentsRepository.GetAll();
}
public IQueryable<tblLegal_Payments> GettblLegal_Paymentss(Expression<Func<tblLegal_Payments, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegal_PaymentsRepository.GetMany(where);
}
public tblLegal_Payments GettblLegal_PaymentsById(int id)
{
 return _tblLegal_PaymentsRepository.GetById(id);
}
public void InserttblLegal_Payments(tblLegal_Payments objtblLegal_Payments)
{
_tblLegal_PaymentsRepository.Add(objtblLegal_Payments);
_unitOfWork.Commit();
}
public void InsertBulktblLegal_Payments(IEnumerable<tblLegal_Payments> objtblLegal_Payments)
{
foreach (var item in objtblLegal_Payments)
{
 _tblLegal_PaymentsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegal_Payments(tblLegal_Payments objtblLegal_Payments)
{
   _tblLegal_PaymentsRepository.Update(objtblLegal_Payments);
   _unitOfWork.Commit();
 }
public void DeletetblLegal_Payments(tblLegal_Payments objtblLegal_Payments)
{
    _tblLegal_PaymentsRepository.Delete(objtblLegal_Payments);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegal_PaymentsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegal_PaymentsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegal_PaymentsRepository != null)
       {
           _tblLegal_PaymentsRepository.Dispose();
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
 ~tblLegal_PaymentsService()
 {
     Dispose();
 }
}
}
