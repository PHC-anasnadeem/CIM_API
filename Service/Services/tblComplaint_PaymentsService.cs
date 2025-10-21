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
public class tblComplaint_PaymentsService : ItblComplaint_PaymentsService
{
private readonly ItblComplaint_PaymentsRepository _tblComplaint_PaymentsRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_PaymentsService(ItblComplaint_PaymentsRepository objtblComplaint_PaymentsRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_PaymentsRepository = objtblComplaint_PaymentsRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_PaymentsService Members
public IEnumerable<tblComplaint_Payments> GettblComplaint_Paymentss()
{
 return _tblComplaint_PaymentsRepository.GetAll();
}
public IQueryable<tblComplaint_Payments> GettblComplaint_Paymentss(Expression<Func<tblComplaint_Payments, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_PaymentsRepository.GetMany(where);
}
public tblComplaint_Payments GettblComplaint_PaymentsById(int id)
{
 return _tblComplaint_PaymentsRepository.GetById(id);
}
public void InserttblComplaint_Payments(tblComplaint_Payments objtblComplaint_Payments)
{
_tblComplaint_PaymentsRepository.Add(objtblComplaint_Payments);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_Payments(IEnumerable<tblComplaint_Payments> objtblComplaint_Payments)
{
foreach (var item in objtblComplaint_Payments)
{
 _tblComplaint_PaymentsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_Payments(tblComplaint_Payments objtblComplaint_Payments)
{
   _tblComplaint_PaymentsRepository.Update(objtblComplaint_Payments);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_Payments(tblComplaint_Payments objtblComplaint_Payments)
{
    _tblComplaint_PaymentsRepository.Delete(objtblComplaint_Payments);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_PaymentsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_PaymentsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_PaymentsRepository != null)
       {
           _tblComplaint_PaymentsRepository.Dispose();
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
 ~tblComplaint_PaymentsService()
 {
     Dispose();
 }
}
}
