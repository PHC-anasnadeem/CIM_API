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
public class tblCaseLitigationEmailService : ItblCaseLitigationEmailService
{
private readonly ItblCaseLitigationEmailRepository _tblCaseLitigationEmailRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigationEmailService(ItblCaseLitigationEmailRepository objtblCaseLitigationEmailRepository, IUnitofWork unitOfWork)
{
 _tblCaseLitigationEmailRepository = objtblCaseLitigationEmailRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigationEmailService Members
public IEnumerable<tblCaseLitigationEmail> GettblCaseLitigationEmails()
{
 return _tblCaseLitigationEmailRepository.GetAll();
}
public IQueryable<tblCaseLitigationEmail> GettblCaseLitigationEmails(Expression<Func<tblCaseLitigationEmail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigationEmailRepository.GetMany(where);
}
public tblCaseLitigationEmail GettblCaseLitigationEmailById(int id)
{
 return _tblCaseLitigationEmailRepository.GetById(id);
}
public void InserttblCaseLitigationEmail(tblCaseLitigationEmail objtblCaseLitigationEmail)
{
_tblCaseLitigationEmailRepository.Add(objtblCaseLitigationEmail);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigationEmail(IEnumerable<tblCaseLitigationEmail> objtblCaseLitigationEmail)
{
foreach (var item in objtblCaseLitigationEmail)
{
 _tblCaseLitigationEmailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigationEmail(tblCaseLitigationEmail objtblCaseLitigationEmail)
{
   _tblCaseLitigationEmailRepository.Update(objtblCaseLitigationEmail);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigationEmail(tblCaseLitigationEmail objtblCaseLitigationEmail)
{
    _tblCaseLitigationEmailRepository.Delete(objtblCaseLitigationEmail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigationEmailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigationEmailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigationEmailRepository != null)
       {
           _tblCaseLitigationEmailRepository.Dispose();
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
 ~tblCaseLitigationEmailService()
 {
     Dispose();
 }
}
}
