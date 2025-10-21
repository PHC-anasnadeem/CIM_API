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
public class tblFileUpload_Error_AnalysisService : ItblFileUpload_Error_AnalysisService
{
private readonly ItblFileUpload_Error_AnalysisRepository _tblFileUpload_Error_AnalysisRepository;
private readonly IUnitofWork _unitOfWork;
public tblFileUpload_Error_AnalysisService(ItblFileUpload_Error_AnalysisRepository objtblFileUpload_Error_AnalysisRepository, IUnitofWork unitOfWork)
{
 _tblFileUpload_Error_AnalysisRepository = objtblFileUpload_Error_AnalysisRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFileUpload_Error_AnalysisService Members
public IEnumerable<tblFileUpload_Error_Analysis> GettblFileUpload_Error_Analysiss()
{
 return _tblFileUpload_Error_AnalysisRepository.GetAll();
}
public IQueryable<tblFileUpload_Error_Analysis> GettblFileUpload_Error_Analysiss(Expression<Func<tblFileUpload_Error_Analysis, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFileUpload_Error_AnalysisRepository.GetMany(where);
}
public tblFileUpload_Error_Analysis GettblFileUpload_Error_AnalysisById(int id)
{
 return _tblFileUpload_Error_AnalysisRepository.GetById(id);
}
public void InserttblFileUpload_Error_Analysis(tblFileUpload_Error_Analysis objtblFileUpload_Error_Analysis)
{
_tblFileUpload_Error_AnalysisRepository.Add(objtblFileUpload_Error_Analysis);
_unitOfWork.Commit();
}
public void InsertBulktblFileUpload_Error_Analysis(IEnumerable<tblFileUpload_Error_Analysis> objtblFileUpload_Error_Analysis)
{
foreach (var item in objtblFileUpload_Error_Analysis)
{
 _tblFileUpload_Error_AnalysisRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFileUpload_Error_Analysis(tblFileUpload_Error_Analysis objtblFileUpload_Error_Analysis)
{
   _tblFileUpload_Error_AnalysisRepository.Update(objtblFileUpload_Error_Analysis);
   _unitOfWork.Commit();
 }
public void DeletetblFileUpload_Error_Analysis(tblFileUpload_Error_Analysis objtblFileUpload_Error_Analysis)
{
    _tblFileUpload_Error_AnalysisRepository.Delete(objtblFileUpload_Error_Analysis);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFileUpload_Error_AnalysisRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFileUpload_Error_AnalysisRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFileUpload_Error_AnalysisRepository != null)
       {
           _tblFileUpload_Error_AnalysisRepository.Dispose();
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
 ~tblFileUpload_Error_AnalysisService()
 {
     Dispose();
 }
}
}
