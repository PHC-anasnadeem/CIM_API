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
public class tblStatusOfComplianceForReportService : ItblStatusOfComplianceForReportService
{
private readonly ItblStatusOfComplianceForReportRepository _tblStatusOfComplianceForReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblStatusOfComplianceForReportService(ItblStatusOfComplianceForReportRepository objtblStatusOfComplianceForReportRepository, IUnitofWork unitOfWork)
{
 _tblStatusOfComplianceForReportRepository = objtblStatusOfComplianceForReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStatusOfComplianceForReportService Members
public IEnumerable<tblStatusOfComplianceForReport> GettblStatusOfComplianceForReports()
{
 return _tblStatusOfComplianceForReportRepository.GetAll();
}
public IQueryable<tblStatusOfComplianceForReport> GettblStatusOfComplianceForReports(Expression<Func<tblStatusOfComplianceForReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStatusOfComplianceForReportRepository.GetMany(where);
}
public tblStatusOfComplianceForReport GettblStatusOfComplianceForReportById(int id)
{
 return _tblStatusOfComplianceForReportRepository.GetById(id);
}
public void InserttblStatusOfComplianceForReport(tblStatusOfComplianceForReport objtblStatusOfComplianceForReport)
{
_tblStatusOfComplianceForReportRepository.Add(objtblStatusOfComplianceForReport);
_unitOfWork.Commit();
}
public void InsertBulktblStatusOfComplianceForReport(IEnumerable<tblStatusOfComplianceForReport> objtblStatusOfComplianceForReport)
{
foreach (var item in objtblStatusOfComplianceForReport)
{
 _tblStatusOfComplianceForReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStatusOfComplianceForReport(tblStatusOfComplianceForReport objtblStatusOfComplianceForReport)
{
   _tblStatusOfComplianceForReportRepository.Update(objtblStatusOfComplianceForReport);
   _unitOfWork.Commit();
 }
public void DeletetblStatusOfComplianceForReport(tblStatusOfComplianceForReport objtblStatusOfComplianceForReport)
{
    _tblStatusOfComplianceForReportRepository.Delete(objtblStatusOfComplianceForReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStatusOfComplianceForReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStatusOfComplianceForReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStatusOfComplianceForReportRepository != null)
       {
           _tblStatusOfComplianceForReportRepository.Dispose();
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
 ~tblStatusOfComplianceForReportService()
 {
     Dispose();
 }
}
}
