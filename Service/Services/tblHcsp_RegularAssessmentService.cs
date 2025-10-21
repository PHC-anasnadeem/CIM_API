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
public class tblHcsp_RegularAssessmentService : ItblHcsp_RegularAssessmentService
{
private readonly ItblHcsp_RegularAssessmentRepository _tblHcsp_RegularAssessmentRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_RegularAssessmentService(ItblHcsp_RegularAssessmentRepository objtblHcsp_RegularAssessmentRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_RegularAssessmentRepository = objtblHcsp_RegularAssessmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_RegularAssessmentService Members
public IEnumerable<tblHcsp_RegularAssessment> GettblHcsp_RegularAssessments()
{
 return _tblHcsp_RegularAssessmentRepository.GetAll();
}
public IQueryable<tblHcsp_RegularAssessment> GettblHcsp_RegularAssessments(Expression<Func<tblHcsp_RegularAssessment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_RegularAssessmentRepository.GetMany(where);
}
public tblHcsp_RegularAssessment GettblHcsp_RegularAssessmentById(int id)
{
 return _tblHcsp_RegularAssessmentRepository.GetById(id);
}
public void InserttblHcsp_RegularAssessment(tblHcsp_RegularAssessment objtblHcsp_RegularAssessment)
{
_tblHcsp_RegularAssessmentRepository.Add(objtblHcsp_RegularAssessment);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_RegularAssessment(IEnumerable<tblHcsp_RegularAssessment> objtblHcsp_RegularAssessment)
{
foreach (var item in objtblHcsp_RegularAssessment)
{
 _tblHcsp_RegularAssessmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_RegularAssessment(tblHcsp_RegularAssessment objtblHcsp_RegularAssessment)
{
   _tblHcsp_RegularAssessmentRepository.Update(objtblHcsp_RegularAssessment);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_RegularAssessment(tblHcsp_RegularAssessment objtblHcsp_RegularAssessment)
{
    _tblHcsp_RegularAssessmentRepository.Delete(objtblHcsp_RegularAssessment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_RegularAssessmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_RegularAssessmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_RegularAssessmentRepository != null)
       {
           _tblHcsp_RegularAssessmentRepository.Dispose();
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
 ~tblHcsp_RegularAssessmentService()
 {
     Dispose();
 }
}
}
