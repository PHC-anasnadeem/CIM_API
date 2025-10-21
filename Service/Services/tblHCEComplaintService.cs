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
public class tblHCEComplaintService : ItblHCEComplaintService
{
private readonly ItblHCEComplaintRepository _tblHCEComplaintRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCEComplaintService(ItblHCEComplaintRepository objtblHCEComplaintRepository, IUnitofWork unitOfWork)
{
 _tblHCEComplaintRepository = objtblHCEComplaintRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCEComplaintService Members
public IEnumerable<tblHCEComplaint> GettblHCEComplaints()
{
 return _tblHCEComplaintRepository.GetAll();
}
public IQueryable<tblHCEComplaint> GettblHCEComplaints(Expression<Func<tblHCEComplaint, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCEComplaintRepository.GetMany(where);
}
public tblHCEComplaint GettblHCEComplaintById(int id)
{
 return _tblHCEComplaintRepository.GetById(id);
}
public void InserttblHCEComplaint(tblHCEComplaint objtblHCEComplaint)
{
_tblHCEComplaintRepository.Add(objtblHCEComplaint);
_unitOfWork.Commit();
}
public void InsertBulktblHCEComplaint(IEnumerable<tblHCEComplaint> objtblHCEComplaint)
{
foreach (var item in objtblHCEComplaint)
{
 _tblHCEComplaintRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCEComplaint(tblHCEComplaint objtblHCEComplaint)
{
   _tblHCEComplaintRepository.Update(objtblHCEComplaint);
   _unitOfWork.Commit();
 }
public void DeletetblHCEComplaint(tblHCEComplaint objtblHCEComplaint)
{
    _tblHCEComplaintRepository.Delete(objtblHCEComplaint);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCEComplaintRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCEComplaintRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCEComplaintRepository != null)
       {
           _tblHCEComplaintRepository.Dispose();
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
 ~tblHCEComplaintService()
 {
     Dispose();
 }
}
}
