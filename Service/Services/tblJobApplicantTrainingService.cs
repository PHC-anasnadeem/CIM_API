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
public class tblJobApplicantTrainingService : ItblJobApplicantTrainingService
{
private readonly ItblJobApplicantTrainingRepository _tblJobApplicantTrainingRepository;
private readonly IUnitofWork _unitOfWork;
public tblJobApplicantTrainingService(ItblJobApplicantTrainingRepository objtblJobApplicantTrainingRepository, IUnitofWork unitOfWork)
{
 _tblJobApplicantTrainingRepository = objtblJobApplicantTrainingRepository;
 _unitOfWork = unitOfWork;
}
#region ItblJobApplicantTrainingService Members
public IEnumerable<tblJobApplicantTraining> GettblJobApplicantTrainings()
{
 return _tblJobApplicantTrainingRepository.GetAll();
}
public IQueryable<tblJobApplicantTraining> GettblJobApplicantTrainings(Expression<Func<tblJobApplicantTraining, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblJobApplicantTrainingRepository.GetMany(where);
}
public tblJobApplicantTraining GettblJobApplicantTrainingById(int id)
{
 return _tblJobApplicantTrainingRepository.GetById(id);
}
public void InserttblJobApplicantTraining(tblJobApplicantTraining objtblJobApplicantTraining)
{
_tblJobApplicantTrainingRepository.Add(objtblJobApplicantTraining);
_unitOfWork.Commit();
}
public void InsertBulktblJobApplicantTraining(IEnumerable<tblJobApplicantTraining> objtblJobApplicantTraining)
{
foreach (var item in objtblJobApplicantTraining)
{
 _tblJobApplicantTrainingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblJobApplicantTraining(tblJobApplicantTraining objtblJobApplicantTraining)
{
   _tblJobApplicantTrainingRepository.Update(objtblJobApplicantTraining);
   _unitOfWork.Commit();
 }
public void DeletetblJobApplicantTraining(tblJobApplicantTraining objtblJobApplicantTraining)
{
    _tblJobApplicantTrainingRepository.Delete(objtblJobApplicantTraining);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblJobApplicantTrainingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblJobApplicantTrainingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblJobApplicantTrainingRepository != null)
       {
           _tblJobApplicantTrainingRepository.Dispose();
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
 ~tblJobApplicantTrainingService()
 {
     Dispose();
 }
}
}
