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
public class tblDirectorateWiseCaseLitigationReportService : ItblDirectorateWiseCaseLitigationReportService
{
private readonly ItblDirectorateWiseCaseLitigationReportRepository _tblDirectorateWiseCaseLitigationReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblDirectorateWiseCaseLitigationReportService(ItblDirectorateWiseCaseLitigationReportRepository objtblDirectorateWiseCaseLitigationReportRepository, IUnitofWork unitOfWork)
{
 _tblDirectorateWiseCaseLitigationReportRepository = objtblDirectorateWiseCaseLitigationReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDirectorateWiseCaseLitigationReportService Members
public IEnumerable<tblDirectorateWiseCaseLitigationReport> GettblDirectorateWiseCaseLitigationReports()
{
 return _tblDirectorateWiseCaseLitigationReportRepository.GetAll();
}
public IQueryable<tblDirectorateWiseCaseLitigationReport> GettblDirectorateWiseCaseLitigationReports(Expression<Func<tblDirectorateWiseCaseLitigationReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDirectorateWiseCaseLitigationReportRepository.GetMany(where);
}
public tblDirectorateWiseCaseLitigationReport GettblDirectorateWiseCaseLitigationReportById(int id)
{
 return _tblDirectorateWiseCaseLitigationReportRepository.GetById(id);
}
public void InserttblDirectorateWiseCaseLitigationReport(tblDirectorateWiseCaseLitigationReport objtblDirectorateWiseCaseLitigationReport)
{
_tblDirectorateWiseCaseLitigationReportRepository.Add(objtblDirectorateWiseCaseLitigationReport);
_unitOfWork.Commit();
}
public void InsertBulktblDirectorateWiseCaseLitigationReport(IEnumerable<tblDirectorateWiseCaseLitigationReport> objtblDirectorateWiseCaseLitigationReport)
{
foreach (var item in objtblDirectorateWiseCaseLitigationReport)
{
 _tblDirectorateWiseCaseLitigationReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDirectorateWiseCaseLitigationReport(tblDirectorateWiseCaseLitigationReport objtblDirectorateWiseCaseLitigationReport)
{
   _tblDirectorateWiseCaseLitigationReportRepository.Update(objtblDirectorateWiseCaseLitigationReport);
   _unitOfWork.Commit();
 }
public void DeletetblDirectorateWiseCaseLitigationReport(tblDirectorateWiseCaseLitigationReport objtblDirectorateWiseCaseLitigationReport)
{
    _tblDirectorateWiseCaseLitigationReportRepository.Delete(objtblDirectorateWiseCaseLitigationReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDirectorateWiseCaseLitigationReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDirectorateWiseCaseLitigationReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDirectorateWiseCaseLitigationReportRepository != null)
       {
           _tblDirectorateWiseCaseLitigationReportRepository.Dispose();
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
 ~tblDirectorateWiseCaseLitigationReportService()
 {
     Dispose();
 }
}
}
