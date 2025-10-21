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
public class tblLicensing_DeRegEmailService : ItblLicensing_DeRegEmailService
{
private readonly ItblLicensing_DeRegEmailRepository _tblLicensing_DeRegEmailRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensing_DeRegEmailService(ItblLicensing_DeRegEmailRepository objtblLicensing_DeRegEmailRepository, IUnitofWork unitOfWork)
{
 _tblLicensing_DeRegEmailRepository = objtblLicensing_DeRegEmailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensing_DeRegEmailService Members
public IEnumerable<tblLicensing_DeRegEmail> GettblLicensing_DeRegEmails()
{
 return _tblLicensing_DeRegEmailRepository.GetAll();
}
public IQueryable<tblLicensing_DeRegEmail> GettblLicensing_DeRegEmails(Expression<Func<tblLicensing_DeRegEmail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensing_DeRegEmailRepository.GetMany(where);
}
public tblLicensing_DeRegEmail GettblLicensing_DeRegEmailById(int id)
{
 return _tblLicensing_DeRegEmailRepository.GetById(id);
}
public void InserttblLicensing_DeRegEmail(tblLicensing_DeRegEmail objtblLicensing_DeRegEmail)
{
_tblLicensing_DeRegEmailRepository.Add(objtblLicensing_DeRegEmail);
_unitOfWork.Commit();
}
public void InsertBulktblLicensing_DeRegEmail(IEnumerable<tblLicensing_DeRegEmail> objtblLicensing_DeRegEmail)
{
foreach (var item in objtblLicensing_DeRegEmail)
{
 _tblLicensing_DeRegEmailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensing_DeRegEmail(tblLicensing_DeRegEmail objtblLicensing_DeRegEmail)
{
   _tblLicensing_DeRegEmailRepository.Update(objtblLicensing_DeRegEmail);
   _unitOfWork.Commit();
 }
public void DeletetblLicensing_DeRegEmail(tblLicensing_DeRegEmail objtblLicensing_DeRegEmail)
{
    _tblLicensing_DeRegEmailRepository.Delete(objtblLicensing_DeRegEmail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensing_DeRegEmailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensing_DeRegEmailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensing_DeRegEmailRepository != null)
       {
           _tblLicensing_DeRegEmailRepository.Dispose();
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
 ~tblLicensing_DeRegEmailService()
 {
     Dispose();
 }
}
}
