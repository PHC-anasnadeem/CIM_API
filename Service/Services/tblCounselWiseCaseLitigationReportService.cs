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
public class tblCounselWiseCaseLitigationReportService : ItblCounselWiseCaseLitigationReportService
{
private readonly ItblCounselWiseCaseLitigationReportRepository _tblCounselWiseCaseLitigationReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblCounselWiseCaseLitigationReportService(ItblCounselWiseCaseLitigationReportRepository objtblCounselWiseCaseLitigationReportRepository, IUnitofWork unitOfWork)
{
 _tblCounselWiseCaseLitigationReportRepository = objtblCounselWiseCaseLitigationReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCounselWiseCaseLitigationReportService Members
public IEnumerable<tblCounselWiseCaseLitigationReport> GettblCounselWiseCaseLitigationReports()
{
 return _tblCounselWiseCaseLitigationReportRepository.GetAll();
}
public IQueryable<tblCounselWiseCaseLitigationReport> GettblCounselWiseCaseLitigationReports(Expression<Func<tblCounselWiseCaseLitigationReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCounselWiseCaseLitigationReportRepository.GetMany(where);
}
public tblCounselWiseCaseLitigationReport GettblCounselWiseCaseLitigationReportById(int id)
{
 return _tblCounselWiseCaseLitigationReportRepository.GetById(id);
}
public void InserttblCounselWiseCaseLitigationReport(tblCounselWiseCaseLitigationReport objtblCounselWiseCaseLitigationReport)
{
_tblCounselWiseCaseLitigationReportRepository.Add(objtblCounselWiseCaseLitigationReport);
_unitOfWork.Commit();
}
public void InsertBulktblCounselWiseCaseLitigationReport(IEnumerable<tblCounselWiseCaseLitigationReport> objtblCounselWiseCaseLitigationReport)
{
foreach (var item in objtblCounselWiseCaseLitigationReport)
{
 _tblCounselWiseCaseLitigationReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCounselWiseCaseLitigationReport(tblCounselWiseCaseLitigationReport objtblCounselWiseCaseLitigationReport)
{
   _tblCounselWiseCaseLitigationReportRepository.Update(objtblCounselWiseCaseLitigationReport);
   _unitOfWork.Commit();
 }
public void DeletetblCounselWiseCaseLitigationReport(tblCounselWiseCaseLitigationReport objtblCounselWiseCaseLitigationReport)
{
    _tblCounselWiseCaseLitigationReportRepository.Delete(objtblCounselWiseCaseLitigationReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCounselWiseCaseLitigationReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCounselWiseCaseLitigationReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCounselWiseCaseLitigationReportRepository != null)
       {
           _tblCounselWiseCaseLitigationReportRepository.Dispose();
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
 ~tblCounselWiseCaseLitigationReportService()
 {
     Dispose();
 }
}
}
