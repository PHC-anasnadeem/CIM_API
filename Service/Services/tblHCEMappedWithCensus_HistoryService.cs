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
public class tblHCEMappedWithCensus_HistoryService : ItblHCEMappedWithCensus_HistoryService
{
private readonly ItblHCEMappedWithCensus_HistoryRepository _tblHCEMappedWithCensus_HistoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCEMappedWithCensus_HistoryService(ItblHCEMappedWithCensus_HistoryRepository objtblHCEMappedWithCensus_HistoryRepository, IUnitofWork unitOfWork)
{
 _tblHCEMappedWithCensus_HistoryRepository = objtblHCEMappedWithCensus_HistoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCEMappedWithCensus_HistoryService Members
public IEnumerable<tblHCEMappedWithCensus_History> GettblHCEMappedWithCensus_Historys()
{
 return _tblHCEMappedWithCensus_HistoryRepository.GetAll();
}
public IQueryable<tblHCEMappedWithCensus_History> GettblHCEMappedWithCensus_Historys(Expression<Func<tblHCEMappedWithCensus_History, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCEMappedWithCensus_HistoryRepository.GetMany(where);
}
public tblHCEMappedWithCensus_History GettblHCEMappedWithCensus_HistoryById(int id)
{
 return _tblHCEMappedWithCensus_HistoryRepository.GetById(id);
}
public void InserttblHCEMappedWithCensus_History(tblHCEMappedWithCensus_History objtblHCEMappedWithCensus_History)
{
_tblHCEMappedWithCensus_HistoryRepository.Add(objtblHCEMappedWithCensus_History);
_unitOfWork.Commit();
}
public void InsertBulktblHCEMappedWithCensus_History(IEnumerable<tblHCEMappedWithCensus_History> objtblHCEMappedWithCensus_History)
{
foreach (var item in objtblHCEMappedWithCensus_History)
{
 _tblHCEMappedWithCensus_HistoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCEMappedWithCensus_History(tblHCEMappedWithCensus_History objtblHCEMappedWithCensus_History)
{
   _tblHCEMappedWithCensus_HistoryRepository.Update(objtblHCEMappedWithCensus_History);
   _unitOfWork.Commit();
 }
public void DeletetblHCEMappedWithCensus_History(tblHCEMappedWithCensus_History objtblHCEMappedWithCensus_History)
{
    _tblHCEMappedWithCensus_HistoryRepository.Delete(objtblHCEMappedWithCensus_History);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCEMappedWithCensus_HistoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCEMappedWithCensus_HistoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCEMappedWithCensus_HistoryRepository != null)
       {
           _tblHCEMappedWithCensus_HistoryRepository.Dispose();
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
 ~tblHCEMappedWithCensus_HistoryService()
 {
     Dispose();
 }
}
}
