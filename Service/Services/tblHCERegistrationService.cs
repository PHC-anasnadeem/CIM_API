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
public class tblHCERegistrationService : ItblHCERegistrationService
{
private readonly ItblHCERegistrationRepository _tblHCERegistrationRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCERegistrationService(ItblHCERegistrationRepository objtblHCERegistrationRepository, IUnitofWork unitOfWork)
{
 _tblHCERegistrationRepository = objtblHCERegistrationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCERegistrationService Members
public IEnumerable<tblHCERegistration> GettblHCERegistrations()
{
 return _tblHCERegistrationRepository.GetAll();
}
public IQueryable<tblHCERegistration> GettblHCERegistrations(Expression<Func<tblHCERegistration, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCERegistrationRepository.GetMany(where);
}
public tblHCERegistration GettblHCERegistrationById(int id)
{
 return _tblHCERegistrationRepository.GetById(id);
}
public void InserttblHCERegistration(tblHCERegistration objtblHCERegistration)
{
_tblHCERegistrationRepository.Add(objtblHCERegistration);
_unitOfWork.Commit();
}
public void InsertBulktblHCERegistration(IEnumerable<tblHCERegistration> objtblHCERegistration)
{
foreach (var item in objtblHCERegistration)
{
 _tblHCERegistrationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCERegistration(tblHCERegistration objtblHCERegistration)
{
   _tblHCERegistrationRepository.Update(objtblHCERegistration);
   _unitOfWork.Commit();
 }
public void DeletetblHCERegistration(tblHCERegistration objtblHCERegistration)
{
    _tblHCERegistrationRepository.Delete(objtblHCERegistration);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCERegistrationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCERegistrationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCERegistrationRepository != null)
       {
           _tblHCERegistrationRepository.Dispose();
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
 ~tblHCERegistrationService()
 {
     Dispose();
 }
}
}
