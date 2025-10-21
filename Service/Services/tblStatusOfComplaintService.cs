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
public class tblStatusOfComplaintService : ItblStatusOfComplaintService
{
private readonly ItblStatusOfComplaintRepository _tblStatusOfComplaintRepository;
private readonly IUnitofWork _unitOfWork;
public tblStatusOfComplaintService(ItblStatusOfComplaintRepository objtblStatusOfComplaintRepository, IUnitofWork unitOfWork)
{
 _tblStatusOfComplaintRepository = objtblStatusOfComplaintRepository;
 _unitOfWork = unitOfWork;
}
#region ItblStatusOfComplaintService Members
public IEnumerable<tblStatusOfComplaint> GettblStatusOfComplaints()
{
 return _tblStatusOfComplaintRepository.GetAll();
}
public IQueryable<tblStatusOfComplaint> GettblStatusOfComplaints(Expression<Func<tblStatusOfComplaint, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblStatusOfComplaintRepository.GetMany(where);
}
public tblStatusOfComplaint GettblStatusOfComplaintById(int id)
{
 return _tblStatusOfComplaintRepository.GetById(id);
}
public void InserttblStatusOfComplaint(tblStatusOfComplaint objtblStatusOfComplaint)
{
_tblStatusOfComplaintRepository.Add(objtblStatusOfComplaint);
_unitOfWork.Commit();
}
public void InsertBulktblStatusOfComplaint(IEnumerable<tblStatusOfComplaint> objtblStatusOfComplaint)
{
foreach (var item in objtblStatusOfComplaint)
{
 _tblStatusOfComplaintRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblStatusOfComplaint(tblStatusOfComplaint objtblStatusOfComplaint)
{
   _tblStatusOfComplaintRepository.Update(objtblStatusOfComplaint);
   _unitOfWork.Commit();
 }
public void DeletetblStatusOfComplaint(tblStatusOfComplaint objtblStatusOfComplaint)
{
    _tblStatusOfComplaintRepository.Delete(objtblStatusOfComplaint);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblStatusOfComplaintRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblStatusOfComplaintRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblStatusOfComplaintRepository != null)
       {
           _tblStatusOfComplaintRepository.Dispose();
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
 ~tblStatusOfComplaintService()
 {
     Dispose();
 }
}
}
