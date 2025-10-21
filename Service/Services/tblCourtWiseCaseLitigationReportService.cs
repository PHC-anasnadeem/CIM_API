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
public class tblCourtWiseCaseLitigationReportService : ItblCourtWiseCaseLitigationReportService
{
private readonly ItblCourtWiseCaseLitigationReportRepository _tblCourtWiseCaseLitigationReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblCourtWiseCaseLitigationReportService(ItblCourtWiseCaseLitigationReportRepository objtblCourtWiseCaseLitigationReportRepository, IUnitofWork unitOfWork)
{
 _tblCourtWiseCaseLitigationReportRepository = objtblCourtWiseCaseLitigationReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCourtWiseCaseLitigationReportService Members
public IEnumerable<tblCourtWiseCaseLitigationReport> GettblCourtWiseCaseLitigationReports()
{
 return _tblCourtWiseCaseLitigationReportRepository.GetAll();
}
public IQueryable<tblCourtWiseCaseLitigationReport> GettblCourtWiseCaseLitigationReports(Expression<Func<tblCourtWiseCaseLitigationReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCourtWiseCaseLitigationReportRepository.GetMany(where);
}
public tblCourtWiseCaseLitigationReport GettblCourtWiseCaseLitigationReportById(int id)
{
 return _tblCourtWiseCaseLitigationReportRepository.GetById(id);
}
public void InserttblCourtWiseCaseLitigationReport(tblCourtWiseCaseLitigationReport objtblCourtWiseCaseLitigationReport)
{
_tblCourtWiseCaseLitigationReportRepository.Add(objtblCourtWiseCaseLitigationReport);
_unitOfWork.Commit();
}
public void InsertBulktblCourtWiseCaseLitigationReport(IEnumerable<tblCourtWiseCaseLitigationReport> objtblCourtWiseCaseLitigationReport)
{
foreach (var item in objtblCourtWiseCaseLitigationReport)
{
 _tblCourtWiseCaseLitigationReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCourtWiseCaseLitigationReport(tblCourtWiseCaseLitigationReport objtblCourtWiseCaseLitigationReport)
{
   _tblCourtWiseCaseLitigationReportRepository.Update(objtblCourtWiseCaseLitigationReport);
   _unitOfWork.Commit();
 }
public void DeletetblCourtWiseCaseLitigationReport(tblCourtWiseCaseLitigationReport objtblCourtWiseCaseLitigationReport)
{
    _tblCourtWiseCaseLitigationReportRepository.Delete(objtblCourtWiseCaseLitigationReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCourtWiseCaseLitigationReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCourtWiseCaseLitigationReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCourtWiseCaseLitigationReportRepository != null)
       {
           _tblCourtWiseCaseLitigationReportRepository.Dispose();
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
 ~tblCourtWiseCaseLitigationReportService()
 {
     Dispose();
 }
}
}
