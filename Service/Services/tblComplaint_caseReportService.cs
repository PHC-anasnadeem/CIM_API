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
public class tblComplaint_caseReportService : ItblComplaint_caseReportService
{
private readonly ItblComplaint_caseReportRepository _tblComplaint_caseReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_caseReportService(ItblComplaint_caseReportRepository objtblComplaint_caseReportRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_caseReportRepository = objtblComplaint_caseReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_caseReportService Members
public IEnumerable<tblComplaint_caseReport> GettblComplaint_caseReports()
{
 return _tblComplaint_caseReportRepository.GetAll();
}
public IQueryable<tblComplaint_caseReport> GettblComplaint_caseReports(Expression<Func<tblComplaint_caseReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_caseReportRepository.GetMany(where);
}
public tblComplaint_caseReport GettblComplaint_caseReportById(int id)
{
 return _tblComplaint_caseReportRepository.GetById(id);
}
public void InserttblComplaint_caseReport(tblComplaint_caseReport objtblComplaint_caseReport)
{
_tblComplaint_caseReportRepository.Add(objtblComplaint_caseReport);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_caseReport(IEnumerable<tblComplaint_caseReport> objtblComplaint_caseReport)
{
foreach (var item in objtblComplaint_caseReport)
{
 _tblComplaint_caseReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_caseReport(tblComplaint_caseReport objtblComplaint_caseReport)
{
   _tblComplaint_caseReportRepository.Update(objtblComplaint_caseReport);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_caseReport(tblComplaint_caseReport objtblComplaint_caseReport)
{
    _tblComplaint_caseReportRepository.Delete(objtblComplaint_caseReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_caseReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_caseReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_caseReportRepository != null)
       {
           _tblComplaint_caseReportRepository.Dispose();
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
 ~tblComplaint_caseReportService()
 {
     Dispose();
 }
}
}
