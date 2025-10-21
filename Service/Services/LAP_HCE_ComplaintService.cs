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
public class LAP_HCE_ComplaintService : ILAP_HCE_ComplaintService
{
private readonly ILAP_HCE_ComplaintRepository _LAP_HCE_ComplaintRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_HCE_ComplaintService(ILAP_HCE_ComplaintRepository objLAP_HCE_ComplaintRepository, IUnitofWork unitOfWork)
{
 _LAP_HCE_ComplaintRepository = objLAP_HCE_ComplaintRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_HCE_ComplaintService Members
public IEnumerable<LAP_HCE_Complaint> GetLAP_HCE_Complaints()
{
 return _LAP_HCE_ComplaintRepository.GetAll();
}
public IQueryable<LAP_HCE_Complaint> GetLAP_HCE_Complaints(Expression<Func<LAP_HCE_Complaint, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_HCE_ComplaintRepository.GetMany(where);
}
public LAP_HCE_Complaint GetLAP_HCE_ComplaintById(int id)
{
 return _LAP_HCE_ComplaintRepository.GetById(id);
}
public void InsertLAP_HCE_Complaint(LAP_HCE_Complaint objLAP_HCE_Complaint)
{
_LAP_HCE_ComplaintRepository.Add(objLAP_HCE_Complaint);
_unitOfWork.Commit();
}
public void InsertBulkLAP_HCE_Complaint(IEnumerable<LAP_HCE_Complaint> objLAP_HCE_Complaint)
{
foreach (var item in objLAP_HCE_Complaint)
{
 _LAP_HCE_ComplaintRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_HCE_Complaint(LAP_HCE_Complaint objLAP_HCE_Complaint)
{
   _LAP_HCE_ComplaintRepository.Update(objLAP_HCE_Complaint);
   _unitOfWork.Commit();
 }
public void DeleteLAP_HCE_Complaint(LAP_HCE_Complaint objLAP_HCE_Complaint)
{
    _LAP_HCE_ComplaintRepository.Delete(objLAP_HCE_Complaint);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_HCE_ComplaintRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_HCE_ComplaintRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_HCE_ComplaintRepository != null)
       {
           _LAP_HCE_ComplaintRepository.Dispose();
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
 ~LAP_HCE_ComplaintService()
 {
     Dispose();
 }
}
}
