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
public class tblCounselWise_OtherCaseLitigationReportService : ItblCounselWise_OtherCaseLitigationReportService
{
private readonly ItblCounselWise_OtherCaseLitigationReportRepository _tblCounselWise_OtherCaseLitigationReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblCounselWise_OtherCaseLitigationReportService(ItblCounselWise_OtherCaseLitigationReportRepository objtblCounselWise_OtherCaseLitigationReportRepository, IUnitofWork unitOfWork)
{
 _tblCounselWise_OtherCaseLitigationReportRepository = objtblCounselWise_OtherCaseLitigationReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCounselWise_OtherCaseLitigationReportService Members
public IEnumerable<tblCounselWise_OtherCaseLitigationReport> GettblCounselWise_OtherCaseLitigationReports()
{
 return _tblCounselWise_OtherCaseLitigationReportRepository.GetAll();
}
public IQueryable<tblCounselWise_OtherCaseLitigationReport> GettblCounselWise_OtherCaseLitigationReports(Expression<Func<tblCounselWise_OtherCaseLitigationReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCounselWise_OtherCaseLitigationReportRepository.GetMany(where);
}
public tblCounselWise_OtherCaseLitigationReport GettblCounselWise_OtherCaseLitigationReportById(int id)
{
 return _tblCounselWise_OtherCaseLitigationReportRepository.GetById(id);
}
public void InserttblCounselWise_OtherCaseLitigationReport(tblCounselWise_OtherCaseLitigationReport objtblCounselWise_OtherCaseLitigationReport)
{
_tblCounselWise_OtherCaseLitigationReportRepository.Add(objtblCounselWise_OtherCaseLitigationReport);
_unitOfWork.Commit();
}
public void InsertBulktblCounselWise_OtherCaseLitigationReport(IEnumerable<tblCounselWise_OtherCaseLitigationReport> objtblCounselWise_OtherCaseLitigationReport)
{
foreach (var item in objtblCounselWise_OtherCaseLitigationReport)
{
 _tblCounselWise_OtherCaseLitigationReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCounselWise_OtherCaseLitigationReport(tblCounselWise_OtherCaseLitigationReport objtblCounselWise_OtherCaseLitigationReport)
{
   _tblCounselWise_OtherCaseLitigationReportRepository.Update(objtblCounselWise_OtherCaseLitigationReport);
   _unitOfWork.Commit();
 }
public void DeletetblCounselWise_OtherCaseLitigationReport(tblCounselWise_OtherCaseLitigationReport objtblCounselWise_OtherCaseLitigationReport)
{
    _tblCounselWise_OtherCaseLitigationReportRepository.Delete(objtblCounselWise_OtherCaseLitigationReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCounselWise_OtherCaseLitigationReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCounselWise_OtherCaseLitigationReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCounselWise_OtherCaseLitigationReportRepository != null)
       {
           _tblCounselWise_OtherCaseLitigationReportRepository.Dispose();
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
 ~tblCounselWise_OtherCaseLitigationReportService()
 {
     Dispose();
 }
}
}
