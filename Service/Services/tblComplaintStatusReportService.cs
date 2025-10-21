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
public class tblComplaintStatusReportService : ItblComplaintStatusReportService
{
private readonly ItblComplaintStatusReportRepository _tblComplaintStatusReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintStatusReportService(ItblComplaintStatusReportRepository objtblComplaintStatusReportRepository, IUnitofWork unitOfWork)
{
 _tblComplaintStatusReportRepository = objtblComplaintStatusReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintStatusReportService Members
public IEnumerable<tblComplaintStatusReport> GettblComplaintStatusReports()
{
 return _tblComplaintStatusReportRepository.GetAll();
}
public IQueryable<tblComplaintStatusReport> GettblComplaintStatusReports(Expression<Func<tblComplaintStatusReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintStatusReportRepository.GetMany(where);
}
public tblComplaintStatusReport GettblComplaintStatusReportById(int id)
{
 return _tblComplaintStatusReportRepository.GetById(id);
}
public void InserttblComplaintStatusReport(tblComplaintStatusReport objtblComplaintStatusReport)
{
_tblComplaintStatusReportRepository.Add(objtblComplaintStatusReport);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintStatusReport(IEnumerable<tblComplaintStatusReport> objtblComplaintStatusReport)
{
foreach (var item in objtblComplaintStatusReport)
{
 _tblComplaintStatusReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintStatusReport(tblComplaintStatusReport objtblComplaintStatusReport)
{
   _tblComplaintStatusReportRepository.Update(objtblComplaintStatusReport);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintStatusReport(tblComplaintStatusReport objtblComplaintStatusReport)
{
    _tblComplaintStatusReportRepository.Delete(objtblComplaintStatusReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintStatusReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintStatusReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintStatusReportRepository != null)
       {
           _tblComplaintStatusReportRepository.Dispose();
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
 ~tblComplaintStatusReportService()
 {
     Dispose();
 }
}
}
