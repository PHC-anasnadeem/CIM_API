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
public class tblHcsp_PreAssessmentService : ItblHcsp_PreAssessmentService
{
private readonly ItblHcsp_PreAssessmentRepository _tblHcsp_PreAssessmentRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_PreAssessmentService(ItblHcsp_PreAssessmentRepository objtblHcsp_PreAssessmentRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_PreAssessmentRepository = objtblHcsp_PreAssessmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_PreAssessmentService Members
public IEnumerable<tblHcsp_PreAssessment> GettblHcsp_PreAssessments()
{
 return _tblHcsp_PreAssessmentRepository.GetAll();
}
public IQueryable<tblHcsp_PreAssessment> GettblHcsp_PreAssessments(Expression<Func<tblHcsp_PreAssessment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_PreAssessmentRepository.GetMany(where);
}
public tblHcsp_PreAssessment GettblHcsp_PreAssessmentById(int id)
{
 return _tblHcsp_PreAssessmentRepository.GetById(id);
}
public void InserttblHcsp_PreAssessment(tblHcsp_PreAssessment objtblHcsp_PreAssessment)
{
_tblHcsp_PreAssessmentRepository.Add(objtblHcsp_PreAssessment);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_PreAssessment(IEnumerable<tblHcsp_PreAssessment> objtblHcsp_PreAssessment)
{
foreach (var item in objtblHcsp_PreAssessment)
{
 _tblHcsp_PreAssessmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_PreAssessment(tblHcsp_PreAssessment objtblHcsp_PreAssessment)
{
   _tblHcsp_PreAssessmentRepository.Update(objtblHcsp_PreAssessment);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_PreAssessment(tblHcsp_PreAssessment objtblHcsp_PreAssessment)
{
    _tblHcsp_PreAssessmentRepository.Delete(objtblHcsp_PreAssessment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_PreAssessmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_PreAssessmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_PreAssessmentRepository != null)
       {
           _tblHcsp_PreAssessmentRepository.Dispose();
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
 ~tblHcsp_PreAssessmentService()
 {
     Dispose();
 }
}
}
