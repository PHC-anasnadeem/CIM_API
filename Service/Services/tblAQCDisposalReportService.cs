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
public class tblAQCDisposalReportService : ItblAQCDisposalReportService
{
private readonly ItblAQCDisposalReportRepository _tblAQCDisposalReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCDisposalReportService(ItblAQCDisposalReportRepository objtblAQCDisposalReportRepository, IUnitofWork unitOfWork)
{
 _tblAQCDisposalReportRepository = objtblAQCDisposalReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCDisposalReportService Members
public IEnumerable<tblAQCDisposalReport> GettblAQCDisposalReports()
{
 return _tblAQCDisposalReportRepository.GetAll();
}
public IQueryable<tblAQCDisposalReport> GettblAQCDisposalReports(Expression<Func<tblAQCDisposalReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCDisposalReportRepository.GetMany(where);
}
public tblAQCDisposalReport GettblAQCDisposalReportById(int id)
{
 return _tblAQCDisposalReportRepository.GetById(id);
}
public void InserttblAQCDisposalReport(tblAQCDisposalReport objtblAQCDisposalReport)
{
_tblAQCDisposalReportRepository.Add(objtblAQCDisposalReport);
_unitOfWork.Commit();
}
public void InsertBulktblAQCDisposalReport(IEnumerable<tblAQCDisposalReport> objtblAQCDisposalReport)
{
foreach (var item in objtblAQCDisposalReport)
{
 _tblAQCDisposalReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCDisposalReport(tblAQCDisposalReport objtblAQCDisposalReport)
{
   _tblAQCDisposalReportRepository.Update(objtblAQCDisposalReport);
   _unitOfWork.Commit();
 }
public void DeletetblAQCDisposalReport(tblAQCDisposalReport objtblAQCDisposalReport)
{
    _tblAQCDisposalReportRepository.Delete(objtblAQCDisposalReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCDisposalReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCDisposalReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCDisposalReportRepository != null)
       {
           _tblAQCDisposalReportRepository.Dispose();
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
 ~tblAQCDisposalReportService()
 {
     Dispose();
 }
}
}
