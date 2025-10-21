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
public class tblDistrictWise_CategoryWiseTrainingReportService : ItblDistrictWise_CategoryWiseTrainingReportService
{
private readonly ItblDistrictWise_CategoryWiseTrainingReportRepository _tblDistrictWise_CategoryWiseTrainingReportRepository;
private readonly IUnitofWork _unitOfWork;
public tblDistrictWise_CategoryWiseTrainingReportService(ItblDistrictWise_CategoryWiseTrainingReportRepository objtblDistrictWise_CategoryWiseTrainingReportRepository, IUnitofWork unitOfWork)
{
 _tblDistrictWise_CategoryWiseTrainingReportRepository = objtblDistrictWise_CategoryWiseTrainingReportRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDistrictWise_CategoryWiseTrainingReportService Members
public IEnumerable<tblDistrictWise_CategoryWiseTrainingReport> GettblDistrictWise_CategoryWiseTrainingReports()
{
 return _tblDistrictWise_CategoryWiseTrainingReportRepository.GetAll();
}
public IQueryable<tblDistrictWise_CategoryWiseTrainingReport> GettblDistrictWise_CategoryWiseTrainingReports(Expression<Func<tblDistrictWise_CategoryWiseTrainingReport, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDistrictWise_CategoryWiseTrainingReportRepository.GetMany(where);
}
public tblDistrictWise_CategoryWiseTrainingReport GettblDistrictWise_CategoryWiseTrainingReportById(int id)
{
 return _tblDistrictWise_CategoryWiseTrainingReportRepository.GetById(id);
}
public void InserttblDistrictWise_CategoryWiseTrainingReport(tblDistrictWise_CategoryWiseTrainingReport objtblDistrictWise_CategoryWiseTrainingReport)
{
_tblDistrictWise_CategoryWiseTrainingReportRepository.Add(objtblDistrictWise_CategoryWiseTrainingReport);
_unitOfWork.Commit();
}
public void InsertBulktblDistrictWise_CategoryWiseTrainingReport(IEnumerable<tblDistrictWise_CategoryWiseTrainingReport> objtblDistrictWise_CategoryWiseTrainingReport)
{
foreach (var item in objtblDistrictWise_CategoryWiseTrainingReport)
{
 _tblDistrictWise_CategoryWiseTrainingReportRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDistrictWise_CategoryWiseTrainingReport(tblDistrictWise_CategoryWiseTrainingReport objtblDistrictWise_CategoryWiseTrainingReport)
{
   _tblDistrictWise_CategoryWiseTrainingReportRepository.Update(objtblDistrictWise_CategoryWiseTrainingReport);
   _unitOfWork.Commit();
 }
public void DeletetblDistrictWise_CategoryWiseTrainingReport(tblDistrictWise_CategoryWiseTrainingReport objtblDistrictWise_CategoryWiseTrainingReport)
{
    _tblDistrictWise_CategoryWiseTrainingReportRepository.Delete(objtblDistrictWise_CategoryWiseTrainingReport);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDistrictWise_CategoryWiseTrainingReportRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDistrictWise_CategoryWiseTrainingReportRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDistrictWise_CategoryWiseTrainingReportRepository != null)
       {
           _tblDistrictWise_CategoryWiseTrainingReportRepository.Dispose();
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
 ~tblDistrictWise_CategoryWiseTrainingReportService()
 {
     Dispose();
 }
}
}
