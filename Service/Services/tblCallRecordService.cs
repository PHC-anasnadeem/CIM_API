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
public class tblCallRecordService : ItblCallRecordService
{
private readonly ItblCallRecordRepository _tblCallRecordRepository;
private readonly IUnitofWork _unitOfWork;
public tblCallRecordService(ItblCallRecordRepository objtblCallRecordRepository, IUnitofWork unitOfWork)
{
 _tblCallRecordRepository = objtblCallRecordRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCallRecordService Members
public IEnumerable<tblCallRecord> GettblCallRecords()
{
 return _tblCallRecordRepository.GetAll();
}
public IQueryable<tblCallRecord> GettblCallRecords(Expression<Func<tblCallRecord, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCallRecordRepository.GetMany(where);
}
public tblCallRecord GettblCallRecordById(int id)
{
 return _tblCallRecordRepository.GetById(id);
}
public void InserttblCallRecord(tblCallRecord objtblCallRecord)
{
_tblCallRecordRepository.Add(objtblCallRecord);
_unitOfWork.Commit();
}
public void InsertBulktblCallRecord(IEnumerable<tblCallRecord> objtblCallRecord)
{
foreach (var item in objtblCallRecord)
{
 _tblCallRecordRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCallRecord(tblCallRecord objtblCallRecord)
{
   _tblCallRecordRepository.Update(objtblCallRecord);
   _unitOfWork.Commit();
 }
public void DeletetblCallRecord(tblCallRecord objtblCallRecord)
{
    _tblCallRecordRepository.Delete(objtblCallRecord);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCallRecordRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCallRecordRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCallRecordRepository != null)
       {
           _tblCallRecordRepository.Dispose();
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
 ~tblCallRecordService()
 {
     Dispose();
 }
}
}
