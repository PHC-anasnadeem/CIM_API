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
public class tblJobApplicantEducationService : ItblJobApplicantEducationService
{
private readonly ItblJobApplicantEducationRepository _tblJobApplicantEducationRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobApplicantEducationService(ItblJobApplicantEducationRepository objtblJobApplicantEducationRepository, IUnitofWork unitOfWork)
{
 _tblJobApplicantEducationRepository = objtblJobApplicantEducationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobApplicantEducationService Members
public IEnumerable<tblJobApplicantEducation> GettblJobApplicantEducations()
{
 return _tblJobApplicantEducationRepository.GetAll();
}
public IQueryable<tblJobApplicantEducation> GettblJobApplicantEducations(Expression<Func<tblJobApplicantEducation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobApplicantEducationRepository.GetMany(where);
}
public tblJobApplicantEducation GettblJobApplicantEducationById(int id)
{
 return _tblJobApplicantEducationRepository.GetById(id);
}
public void InserttblJobApplicantEducation(tblJobApplicantEducation objtblJobApplicantEducation)
{
_tblJobApplicantEducationRepository.Add(objtblJobApplicantEducation);
_unitOfWork.Commit();
}
public void InsertBulktblJobApplicantEducation(IEnumerable<tblJobApplicantEducation> objtblJobApplicantEducation)
{
foreach (var item in objtblJobApplicantEducation)
{
 _tblJobApplicantEducationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJobApplicantEducation(tblJobApplicantEducation objtblJobApplicantEducation)
{
   _tblJobApplicantEducationRepository.Update(objtblJobApplicantEducation);
   _unitOfWork.Commit();
 }
public void DeletetblJobApplicantEducation(tblJobApplicantEducation objtblJobApplicantEducation)
{
    _tblJobApplicantEducationRepository.Delete(objtblJobApplicantEducation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobApplicantEducationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobApplicantEducationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobApplicantEducationRepository != null)
       {
           _tblJobApplicantEducationRepository.Dispose();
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
 ~tblJobApplicantEducationService()
 {
     Dispose();
 }
}
}
