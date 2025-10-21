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
public class tblComplaintSummaryService : ItblComplaintSummaryService
{
private readonly ItblComplaintSummaryRepository _tblComplaintSummaryRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintSummaryService(ItblComplaintSummaryRepository objtblComplaintSummaryRepository, IUnitofWork unitOfWork)
{
 _tblComplaintSummaryRepository = objtblComplaintSummaryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintSummaryService Members
public IEnumerable<tblComplaintSummary> GettblComplaintSummarys()
{
 return _tblComplaintSummaryRepository.GetAll();
}
public IQueryable<tblComplaintSummary> GettblComplaintSummarys(Expression<Func<tblComplaintSummary, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintSummaryRepository.GetMany(where);
}
public tblComplaintSummary GettblComplaintSummaryById(int id)
{
 return _tblComplaintSummaryRepository.GetById(id);
}
public void InserttblComplaintSummary(tblComplaintSummary objtblComplaintSummary)
{
_tblComplaintSummaryRepository.Add(objtblComplaintSummary);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintSummary(IEnumerable<tblComplaintSummary> objtblComplaintSummary)
{
foreach (var item in objtblComplaintSummary)
{
 _tblComplaintSummaryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintSummary(tblComplaintSummary objtblComplaintSummary)
{
   _tblComplaintSummaryRepository.Update(objtblComplaintSummary);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintSummary(tblComplaintSummary objtblComplaintSummary)
{
    _tblComplaintSummaryRepository.Delete(objtblComplaintSummary);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintSummaryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintSummaryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintSummaryRepository != null)
       {
           _tblComplaintSummaryRepository.Dispose();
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
 ~tblComplaintSummaryService()
 {
     Dispose();
 }
}
}
