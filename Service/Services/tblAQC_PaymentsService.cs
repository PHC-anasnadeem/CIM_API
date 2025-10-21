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
public class tblAQC_PaymentsService : ItblAQC_PaymentsService
{
private readonly ItblAQC_PaymentsRepository _tblAQC_PaymentsRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQC_PaymentsService(ItblAQC_PaymentsRepository objtblAQC_PaymentsRepository, IUnitofWork unitOfWork)
{
 _tblAQC_PaymentsRepository = objtblAQC_PaymentsRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQC_PaymentsService Members
public IEnumerable<tblAQC_Payments> GettblAQC_Paymentss()
{
 return _tblAQC_PaymentsRepository.GetAll();
}
public IQueryable<tblAQC_Payments> GettblAQC_Paymentss(Expression<Func<tblAQC_Payments, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQC_PaymentsRepository.GetMany(where);
}
public tblAQC_Payments GettblAQC_PaymentsById(int id)
{
 return _tblAQC_PaymentsRepository.GetById(id);
}
public void InserttblAQC_Payments(tblAQC_Payments objtblAQC_Payments)
{
_tblAQC_PaymentsRepository.Add(objtblAQC_Payments);
_unitOfWork.Commit();
}
public void InsertBulktblAQC_Payments(IEnumerable<tblAQC_Payments> objtblAQC_Payments)
{
foreach (var item in objtblAQC_Payments)
{
 _tblAQC_PaymentsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQC_Payments(tblAQC_Payments objtblAQC_Payments)
{
   _tblAQC_PaymentsRepository.Update(objtblAQC_Payments);
   _unitOfWork.Commit();
 }
public void DeletetblAQC_Payments(tblAQC_Payments objtblAQC_Payments)
{
    _tblAQC_PaymentsRepository.Delete(objtblAQC_Payments);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQC_PaymentsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQC_PaymentsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQC_PaymentsRepository != null)
       {
           _tblAQC_PaymentsRepository.Dispose();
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
 ~tblAQC_PaymentsService()
 {
     Dispose();
 }
}
}
