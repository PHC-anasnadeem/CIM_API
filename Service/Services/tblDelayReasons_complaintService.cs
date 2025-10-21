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
public class tblDelayReasons_complaintService : ItblDelayReasons_complaintService
{
private readonly ItblDelayReasons_complaintRepository _tblDelayReasons_complaintRepository;
private readonly IUnitofWork _unitOfWork;
public tblDelayReasons_complaintService(ItblDelayReasons_complaintRepository objtblDelayReasons_complaintRepository, IUnitofWork unitOfWork)
{
 _tblDelayReasons_complaintRepository = objtblDelayReasons_complaintRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDelayReasons_complaintService Members
public IEnumerable<tblDelayReasons_complaint> GettblDelayReasons_complaints()
{
 return _tblDelayReasons_complaintRepository.GetAll();
}
public IQueryable<tblDelayReasons_complaint> GettblDelayReasons_complaints(Expression<Func<tblDelayReasons_complaint, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDelayReasons_complaintRepository.GetMany(where);
}
public tblDelayReasons_complaint GettblDelayReasons_complaintById(int id)
{
 return _tblDelayReasons_complaintRepository.GetById(id);
}
public void InserttblDelayReasons_complaint(tblDelayReasons_complaint objtblDelayReasons_complaint)
{
_tblDelayReasons_complaintRepository.Add(objtblDelayReasons_complaint);
_unitOfWork.Commit();
}
public void InsertBulktblDelayReasons_complaint(IEnumerable<tblDelayReasons_complaint> objtblDelayReasons_complaint)
{
foreach (var item in objtblDelayReasons_complaint)
{
 _tblDelayReasons_complaintRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDelayReasons_complaint(tblDelayReasons_complaint objtblDelayReasons_complaint)
{
   _tblDelayReasons_complaintRepository.Update(objtblDelayReasons_complaint);
   _unitOfWork.Commit();
 }
public void DeletetblDelayReasons_complaint(tblDelayReasons_complaint objtblDelayReasons_complaint)
{
    _tblDelayReasons_complaintRepository.Delete(objtblDelayReasons_complaint);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDelayReasons_complaintRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDelayReasons_complaintRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDelayReasons_complaintRepository != null)
       {
           _tblDelayReasons_complaintRepository.Dispose();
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
 ~tblDelayReasons_complaintService()
 {
     Dispose();
 }
}
}
