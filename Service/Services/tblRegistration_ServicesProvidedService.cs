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
public class tblRegistration_ServicesProvidedService : ItblRegistration_ServicesProvidedService
{
private readonly ItblRegistration_ServicesProvidedRepository _tblRegistration_ServicesProvidedRepository;
private readonly IUnitofWork _unitOfWork;
public tblRegistration_ServicesProvidedService(ItblRegistration_ServicesProvidedRepository objtblRegistration_ServicesProvidedRepository, IUnitofWork unitOfWork)
{
 _tblRegistration_ServicesProvidedRepository = objtblRegistration_ServicesProvidedRepository;
 _unitOfWork = unitOfWork;
}
#region ItblRegistration_ServicesProvidedService Members
public IEnumerable<tblRegistration_ServicesProvided> GettblRegistration_ServicesProvideds()
{
 return _tblRegistration_ServicesProvidedRepository.GetAll();
}
public IQueryable<tblRegistration_ServicesProvided> GettblRegistration_ServicesProvideds(Expression<Func<tblRegistration_ServicesProvided, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblRegistration_ServicesProvidedRepository.GetMany(where);
}
public tblRegistration_ServicesProvided GettblRegistration_ServicesProvidedById(int id)
{
 return _tblRegistration_ServicesProvidedRepository.GetById(id);
}
public void InserttblRegistration_ServicesProvided(tblRegistration_ServicesProvided objtblRegistration_ServicesProvided)
{
_tblRegistration_ServicesProvidedRepository.Add(objtblRegistration_ServicesProvided);
_unitOfWork.Commit();
}
public void InsertBulktblRegistration_ServicesProvided(IEnumerable<tblRegistration_ServicesProvided> objtblRegistration_ServicesProvided)
{
foreach (var item in objtblRegistration_ServicesProvided)
{
 _tblRegistration_ServicesProvidedRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblRegistration_ServicesProvided(tblRegistration_ServicesProvided objtblRegistration_ServicesProvided)
{
   _tblRegistration_ServicesProvidedRepository.Update(objtblRegistration_ServicesProvided);
   _unitOfWork.Commit();
 }
public void DeletetblRegistration_ServicesProvided(tblRegistration_ServicesProvided objtblRegistration_ServicesProvided)
{
    _tblRegistration_ServicesProvidedRepository.Delete(objtblRegistration_ServicesProvided);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblRegistration_ServicesProvidedRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblRegistration_ServicesProvidedRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblRegistration_ServicesProvidedRepository != null)
       {
           _tblRegistration_ServicesProvidedRepository.Dispose();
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
 ~tblRegistration_ServicesProvidedService()
 {
     Dispose();
 }
}
}
