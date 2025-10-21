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
public class tblAQCDailyActivityReportService : ItblAQCDailyActivityReportService
{
private readonly ItblAQCDailyActivityReportRepository _tblAQCDailyActivityReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCDailyActivityReportService(ItblAQCDailyActivityReportRepository objtblAQCDailyActivityReportRepository, IUnitofWork unitOfWork)
{
 _tblAQCDailyActivityReportRepository = objtblAQCDailyActivityReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCDailyActivityReportService Members
public IEnumerable<tblAQCDailyActivityReport> GettblAQCDailyActivityReports()
{
 return _tblAQCDailyActivityReportRepository.GetAll();
}
public IQueryable<tblAQCDailyActivityReport> GettblAQCDailyActivityReports(Expression<Func<tblAQCDailyActivityReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCDailyActivityReportRepository.GetMany(where);
}
public tblAQCDailyActivityReport GettblAQCDailyActivityReportById(int id)
{
 return _tblAQCDailyActivityReportRepository.GetById(id);
}
public void InserttblAQCDailyActivityReport(tblAQCDailyActivityReport objtblAQCDailyActivityReport)
{
_tblAQCDailyActivityReportRepository.Add(objtblAQCDailyActivityReport);
_unitOfWork.Commit();
}
public void InsertBulktblAQCDailyActivityReport(IEnumerable<tblAQCDailyActivityReport> objtblAQCDailyActivityReport)
{
foreach (var item in objtblAQCDailyActivityReport)
{
 _tblAQCDailyActivityReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCDailyActivityReport(tblAQCDailyActivityReport objtblAQCDailyActivityReport)
{
   _tblAQCDailyActivityReportRepository.Update(objtblAQCDailyActivityReport);
   _unitOfWork.Commit();
 }
public void DeletetblAQCDailyActivityReport(tblAQCDailyActivityReport objtblAQCDailyActivityReport)
{
    _tblAQCDailyActivityReportRepository.Delete(objtblAQCDailyActivityReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCDailyActivityReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCDailyActivityReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCDailyActivityReportRepository != null)
       {
           _tblAQCDailyActivityReportRepository.Dispose();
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
 ~tblAQCDailyActivityReportService()
 {
     Dispose();
 }
}
}
