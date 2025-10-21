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
public class tblDistrictWiseTrainingReportService : ItblDistrictWiseTrainingReportService
{
private readonly ItblDistrictWiseTrainingReportRepository _tblDistrictWiseTrainingReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblDistrictWiseTrainingReportService(ItblDistrictWiseTrainingReportRepository objtblDistrictWiseTrainingReportRepository, IUnitofWork unitOfWork)
{
 _tblDistrictWiseTrainingReportRepository = objtblDistrictWiseTrainingReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDistrictWiseTrainingReportService Members
public IEnumerable<tblDistrictWiseTrainingReport> GettblDistrictWiseTrainingReports()
{
 return _tblDistrictWiseTrainingReportRepository.GetAll();
}
public IQueryable<tblDistrictWiseTrainingReport> GettblDistrictWiseTrainingReports(Expression<Func<tblDistrictWiseTrainingReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDistrictWiseTrainingReportRepository.GetMany(where);
}
public tblDistrictWiseTrainingReport GettblDistrictWiseTrainingReportById(int id)
{
 return _tblDistrictWiseTrainingReportRepository.GetById(id);
}
public void InserttblDistrictWiseTrainingReport(tblDistrictWiseTrainingReport objtblDistrictWiseTrainingReport)
{
_tblDistrictWiseTrainingReportRepository.Add(objtblDistrictWiseTrainingReport);
_unitOfWork.Commit();
}
public void InsertBulktblDistrictWiseTrainingReport(IEnumerable<tblDistrictWiseTrainingReport> objtblDistrictWiseTrainingReport)
{
foreach (var item in objtblDistrictWiseTrainingReport)
{
 _tblDistrictWiseTrainingReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDistrictWiseTrainingReport(tblDistrictWiseTrainingReport objtblDistrictWiseTrainingReport)
{
   _tblDistrictWiseTrainingReportRepository.Update(objtblDistrictWiseTrainingReport);
   _unitOfWork.Commit();
 }
public void DeletetblDistrictWiseTrainingReport(tblDistrictWiseTrainingReport objtblDistrictWiseTrainingReport)
{
    _tblDistrictWiseTrainingReportRepository.Delete(objtblDistrictWiseTrainingReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDistrictWiseTrainingReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDistrictWiseTrainingReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDistrictWiseTrainingReportRepository != null)
       {
           _tblDistrictWiseTrainingReportRepository.Dispose();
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
 ~tblDistrictWiseTrainingReportService()
 {
     Dispose();
 }
}
}
