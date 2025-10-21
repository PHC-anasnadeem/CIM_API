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
public class Complaint_Update_8FEB2021Service : IComplaint_Update_8FEB2021Service
{
private readonly IComplaint_Update_8FEB2021Repository _Complaint_Update_8FEB2021Repository;
private readonly IUnitofWork _unitOfWork;
public Complaint_Update_8FEB2021Service(IComplaint_Update_8FEB2021Repository objComplaint_Update_8FEB2021Repository, IUnitofWork unitOfWork)
{
 _Complaint_Update_8FEB2021Repository = objComplaint_Update_8FEB2021Repository;
 _unitOfWork = unitOfWork;
}
#region IComplaint_Update_8FEB2021Service Members
public IEnumerable<Complaint_Update_8FEB2021> GetComplaint_Update_8FEB2021s()
{
 return _Complaint_Update_8FEB2021Repository.GetAll();
}
public IQueryable<Complaint_Update_8FEB2021> GetComplaint_Update_8FEB2021s(Expression<Func<Complaint_Update_8FEB2021, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Complaint_Update_8FEB2021Repository.GetMany(where);
}
public Complaint_Update_8FEB2021 GetComplaint_Update_8FEB2021ById(int id)
{
 return _Complaint_Update_8FEB2021Repository.GetById(id);
}
public void InsertComplaint_Update_8FEB2021(Complaint_Update_8FEB2021 objComplaint_Update_8FEB2021)
{
_Complaint_Update_8FEB2021Repository.Add(objComplaint_Update_8FEB2021);
_unitOfWork.Commit();
}
public void InsertBulkComplaint_Update_8FEB2021(IEnumerable<Complaint_Update_8FEB2021> objComplaint_Update_8FEB2021)
{
foreach (var item in objComplaint_Update_8FEB2021)
{
 _Complaint_Update_8FEB2021Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateComplaint_Update_8FEB2021(Complaint_Update_8FEB2021 objComplaint_Update_8FEB2021)
{
   _Complaint_Update_8FEB2021Repository.Update(objComplaint_Update_8FEB2021);
   _unitOfWork.Commit();
 }
public void DeleteComplaint_Update_8FEB2021(Complaint_Update_8FEB2021 objComplaint_Update_8FEB2021)
{
    _Complaint_Update_8FEB2021Repository.Delete(objComplaint_Update_8FEB2021);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Complaint_Update_8FEB2021Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Complaint_Update_8FEB2021Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Complaint_Update_8FEB2021Repository != null)
       {
           _Complaint_Update_8FEB2021Repository.Dispose();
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
 ~Complaint_Update_8FEB2021Service()
 {
     Dispose();
 }
}
}
