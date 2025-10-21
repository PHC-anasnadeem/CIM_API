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
public class tblJobApplicantExperienceService : ItblJobApplicantExperienceService
{
private readonly ItblJobApplicantExperienceRepository _tblJobApplicantExperienceRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobApplicantExperienceService(ItblJobApplicantExperienceRepository objtblJobApplicantExperienceRepository, IUnitofWork unitOfWork)
{
 _tblJobApplicantExperienceRepository = objtblJobApplicantExperienceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobApplicantExperienceService Members
public IEnumerable<tblJobApplicantExperience> GettblJobApplicantExperiences()
{
 return _tblJobApplicantExperienceRepository.GetAll();
}
public IQueryable<tblJobApplicantExperience> GettblJobApplicantExperiences(Expression<Func<tblJobApplicantExperience, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobApplicantExperienceRepository.GetMany(where);
}
public tblJobApplicantExperience GettblJobApplicantExperienceById(int id)
{
 return _tblJobApplicantExperienceRepository.GetById(id);
}
public void InserttblJobApplicantExperience(tblJobApplicantExperience objtblJobApplicantExperience)
{
_tblJobApplicantExperienceRepository.Add(objtblJobApplicantExperience);
_unitOfWork.Commit();
}
public void InsertBulktblJobApplicantExperience(IEnumerable<tblJobApplicantExperience> objtblJobApplicantExperience)
{
foreach (var item in objtblJobApplicantExperience)
{
 _tblJobApplicantExperienceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJobApplicantExperience(tblJobApplicantExperience objtblJobApplicantExperience)
{
   _tblJobApplicantExperienceRepository.Update(objtblJobApplicantExperience);
   _unitOfWork.Commit();
 }
public void DeletetblJobApplicantExperience(tblJobApplicantExperience objtblJobApplicantExperience)
{
    _tblJobApplicantExperienceRepository.Delete(objtblJobApplicantExperience);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobApplicantExperienceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobApplicantExperienceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobApplicantExperienceRepository != null)
       {
           _tblJobApplicantExperienceRepository.Dispose();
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
 ~tblJobApplicantExperienceService()
 {
     Dispose();
 }
}
}
