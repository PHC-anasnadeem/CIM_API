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
public class tblComplaintAssessmentSummaryService : ItblComplaintAssessmentSummaryService
{
private readonly ItblComplaintAssessmentSummaryRepository _tblComplaintAssessmentSummaryRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintAssessmentSummaryService(ItblComplaintAssessmentSummaryRepository objtblComplaintAssessmentSummaryRepository, IUnitofWork unitOfWork)
{
 _tblComplaintAssessmentSummaryRepository = objtblComplaintAssessmentSummaryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintAssessmentSummaryService Members
public IEnumerable<tblComplaintAssessmentSummary> GettblComplaintAssessmentSummarys()
{
 return _tblComplaintAssessmentSummaryRepository.GetAll();
}
public IQueryable<tblComplaintAssessmentSummary> GettblComplaintAssessmentSummarys(Expression<Func<tblComplaintAssessmentSummary, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintAssessmentSummaryRepository.GetMany(where);
}
public tblComplaintAssessmentSummary GettblComplaintAssessmentSummaryById(int id)
{
 return _tblComplaintAssessmentSummaryRepository.GetById(id);
}
public void InserttblComplaintAssessmentSummary(tblComplaintAssessmentSummary objtblComplaintAssessmentSummary)
{
_tblComplaintAssessmentSummaryRepository.Add(objtblComplaintAssessmentSummary);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintAssessmentSummary(IEnumerable<tblComplaintAssessmentSummary> objtblComplaintAssessmentSummary)
{
foreach (var item in objtblComplaintAssessmentSummary)
{
 _tblComplaintAssessmentSummaryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintAssessmentSummary(tblComplaintAssessmentSummary objtblComplaintAssessmentSummary)
{
   _tblComplaintAssessmentSummaryRepository.Update(objtblComplaintAssessmentSummary);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintAssessmentSummary(tblComplaintAssessmentSummary objtblComplaintAssessmentSummary)
{
    _tblComplaintAssessmentSummaryRepository.Delete(objtblComplaintAssessmentSummary);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintAssessmentSummaryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintAssessmentSummaryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintAssessmentSummaryRepository != null)
       {
           _tblComplaintAssessmentSummaryRepository.Dispose();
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
 ~tblComplaintAssessmentSummaryService()
 {
     Dispose();
 }
}
}
