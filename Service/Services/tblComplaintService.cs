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
public class tblComplaintService : ItblComplaintService
{
private readonly ItblComplaintRepository _tblComplaintRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintService(ItblComplaintRepository objtblComplaintRepository, IUnitofWork unitOfWork)
{
 _tblComplaintRepository = objtblComplaintRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintService Members
public IEnumerable<tblComplaint> GettblComplaints()
{
 return _tblComplaintRepository.GetAll();
}
public IQueryable<tblComplaint> GettblComplaints(Expression<Func<tblComplaint, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintRepository.GetMany(where);
}
public tblComplaint GettblComplaintById(int id)
{
 return _tblComplaintRepository.GetById(id);
}
public void InserttblComplaint(tblComplaint objtblComplaint)
{
_tblComplaintRepository.Add(objtblComplaint);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint(IEnumerable<tblComplaint> objtblComplaint)
{
foreach (var item in objtblComplaint)
{
 _tblComplaintRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint(tblComplaint objtblComplaint)
{
   _tblComplaintRepository.Update(objtblComplaint);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint(tblComplaint objtblComplaint)
{
    _tblComplaintRepository.Delete(objtblComplaint);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintRepository != null)
       {
           _tblComplaintRepository.Dispose();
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
 ~tblComplaintService()
 {
     Dispose();
 }
}
}
