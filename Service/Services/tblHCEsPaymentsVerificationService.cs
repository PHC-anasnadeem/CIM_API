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
public class tblHCEsPaymentsVerificationService : ItblHCEsPaymentsVerificationService
{
private readonly ItblHCEsPaymentsVerificationRepository _tblHCEsPaymentsVerificationRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCEsPaymentsVerificationService(ItblHCEsPaymentsVerificationRepository objtblHCEsPaymentsVerificationRepository, IUnitofWork unitOfWork)
{
 _tblHCEsPaymentsVerificationRepository = objtblHCEsPaymentsVerificationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCEsPaymentsVerificationService Members
public IEnumerable<tblHCEsPaymentsVerification> GettblHCEsPaymentsVerifications()
{
 return _tblHCEsPaymentsVerificationRepository.GetAll();
}
public IQueryable<tblHCEsPaymentsVerification> GettblHCEsPaymentsVerifications(Expression<Func<tblHCEsPaymentsVerification, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCEsPaymentsVerificationRepository.GetMany(where);
}
public tblHCEsPaymentsVerification GettblHCEsPaymentsVerificationById(int id)
{
 return _tblHCEsPaymentsVerificationRepository.GetById(id);
}
public void InserttblHCEsPaymentsVerification(tblHCEsPaymentsVerification objtblHCEsPaymentsVerification)
{
_tblHCEsPaymentsVerificationRepository.Add(objtblHCEsPaymentsVerification);
_unitOfWork.Commit();
}
public void InsertBulktblHCEsPaymentsVerification(IEnumerable<tblHCEsPaymentsVerification> objtblHCEsPaymentsVerification)
{
foreach (var item in objtblHCEsPaymentsVerification)
{
 _tblHCEsPaymentsVerificationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCEsPaymentsVerification(tblHCEsPaymentsVerification objtblHCEsPaymentsVerification)
{
   _tblHCEsPaymentsVerificationRepository.Update(objtblHCEsPaymentsVerification);
   _unitOfWork.Commit();
 }
public void DeletetblHCEsPaymentsVerification(tblHCEsPaymentsVerification objtblHCEsPaymentsVerification)
{
    _tblHCEsPaymentsVerificationRepository.Delete(objtblHCEsPaymentsVerification);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCEsPaymentsVerificationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCEsPaymentsVerificationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCEsPaymentsVerificationRepository != null)
       {
           _tblHCEsPaymentsVerificationRepository.Dispose();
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
 ~tblHCEsPaymentsVerificationService()
 {
     Dispose();
 }
}
}
