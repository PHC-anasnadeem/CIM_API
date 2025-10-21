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
public class tblStageWiseCaseLitigationReportService : ItblStageWiseCaseLitigationReportService
{
private readonly ItblStageWiseCaseLitigationReportRepository _tblStageWiseCaseLitigationReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblStageWiseCaseLitigationReportService(ItblStageWiseCaseLitigationReportRepository objtblStageWiseCaseLitigationReportRepository, IUnitofWork unitOfWork)
{
 _tblStageWiseCaseLitigationReportRepository = objtblStageWiseCaseLitigationReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStageWiseCaseLitigationReportService Members
public IEnumerable<tblStageWiseCaseLitigationReport> GettblStageWiseCaseLitigationReports()
{
 return _tblStageWiseCaseLitigationReportRepository.GetAll();
}
public IQueryable<tblStageWiseCaseLitigationReport> GettblStageWiseCaseLitigationReports(Expression<Func<tblStageWiseCaseLitigationReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStageWiseCaseLitigationReportRepository.GetMany(where);
}
public tblStageWiseCaseLitigationReport GettblStageWiseCaseLitigationReportById(int id)
{
 return _tblStageWiseCaseLitigationReportRepository.GetById(id);
}
public void InserttblStageWiseCaseLitigationReport(tblStageWiseCaseLitigationReport objtblStageWiseCaseLitigationReport)
{
_tblStageWiseCaseLitigationReportRepository.Add(objtblStageWiseCaseLitigationReport);
_unitOfWork.Commit();
}
public void InsertBulktblStageWiseCaseLitigationReport(IEnumerable<tblStageWiseCaseLitigationReport> objtblStageWiseCaseLitigationReport)
{
foreach (var item in objtblStageWiseCaseLitigationReport)
{
 _tblStageWiseCaseLitigationReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStageWiseCaseLitigationReport(tblStageWiseCaseLitigationReport objtblStageWiseCaseLitigationReport)
{
   _tblStageWiseCaseLitigationReportRepository.Update(objtblStageWiseCaseLitigationReport);
   _unitOfWork.Commit();
 }
public void DeletetblStageWiseCaseLitigationReport(tblStageWiseCaseLitigationReport objtblStageWiseCaseLitigationReport)
{
    _tblStageWiseCaseLitigationReportRepository.Delete(objtblStageWiseCaseLitigationReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStageWiseCaseLitigationReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStageWiseCaseLitigationReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStageWiseCaseLitigationReportRepository != null)
       {
           _tblStageWiseCaseLitigationReportRepository.Dispose();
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
 ~tblStageWiseCaseLitigationReportService()
 {
     Dispose();
 }
}
}
