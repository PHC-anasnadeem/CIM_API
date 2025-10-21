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
public class tblLicensePaymentService : ItblLicensePaymentService
{
private readonly ItblLicensePaymentRepository _tblLicensePaymentRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensePaymentService(ItblLicensePaymentRepository objtblLicensePaymentRepository, IUnitofWork unitOfWork)
{
 _tblLicensePaymentRepository = objtblLicensePaymentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensePaymentService Members
public IEnumerable<tblLicensePayment> GettblLicensePayments()
{
 return _tblLicensePaymentRepository.GetAll();
}
public IQueryable<tblLicensePayment> GettblLicensePayments(Expression<Func<tblLicensePayment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensePaymentRepository.GetMany(where);
}
public tblLicensePayment GettblLicensePaymentById(int id)
{
 return _tblLicensePaymentRepository.GetById(id);
}
public void InserttblLicensePayment(tblLicensePayment objtblLicensePayment)
{
_tblLicensePaymentRepository.Add(objtblLicensePayment);
_unitOfWork.Commit();
}
public void InsertBulktblLicensePayment(IEnumerable<tblLicensePayment> objtblLicensePayment)
{
foreach (var item in objtblLicensePayment)
{
 _tblLicensePaymentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensePayment(tblLicensePayment objtblLicensePayment)
{
   _tblLicensePaymentRepository.Update(objtblLicensePayment);
   _unitOfWork.Commit();
 }
public void DeletetblLicensePayment(tblLicensePayment objtblLicensePayment)
{
    _tblLicensePaymentRepository.Delete(objtblLicensePayment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensePaymentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensePaymentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensePaymentRepository != null)
       {
           _tblLicensePaymentRepository.Dispose();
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
 ~tblLicensePaymentService()
 {
     Dispose();
 }
}
}
