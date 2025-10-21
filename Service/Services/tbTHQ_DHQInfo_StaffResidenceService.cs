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
public class tbTHQ_DHQInfo_StaffResidenceService : ItbTHQ_DHQInfo_StaffResidenceService
{
private readonly ItbTHQ_DHQInfo_StaffResidenceRepository _tbTHQ_DHQInfo_StaffResidenceRepository;
private readonly IUnitofWork _unitOfWork;
public tbTHQ_DHQInfo_StaffResidenceService(ItbTHQ_DHQInfo_StaffResidenceRepository objtbTHQ_DHQInfo_StaffResidenceRepository, IUnitofWork unitOfWork)
{
 _tbTHQ_DHQInfo_StaffResidenceRepository = objtbTHQ_DHQInfo_StaffResidenceRepository;
 _unitOfWork = unitOfWork;
}
#region ItbTHQ_DHQInfo_StaffResidenceService Members
public IEnumerable<tbTHQ_DHQInfo_StaffResidence> GettbTHQ_DHQInfo_StaffResidences()
{
 return _tbTHQ_DHQInfo_StaffResidenceRepository.GetAll();
}
public IQueryable<tbTHQ_DHQInfo_StaffResidence> GettbTHQ_DHQInfo_StaffResidences(Expression<Func<tbTHQ_DHQInfo_StaffResidence, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbTHQ_DHQInfo_StaffResidenceRepository.GetMany(where);
}
public tbTHQ_DHQInfo_StaffResidence GettbTHQ_DHQInfo_StaffResidenceById(int id)
{
 return _tbTHQ_DHQInfo_StaffResidenceRepository.GetById(id);
}
public void InserttbTHQ_DHQInfo_StaffResidence(tbTHQ_DHQInfo_StaffResidence objtbTHQ_DHQInfo_StaffResidence)
{
_tbTHQ_DHQInfo_StaffResidenceRepository.Add(objtbTHQ_DHQInfo_StaffResidence);
_unitOfWork.Commit();
}
public void InsertBulktbTHQ_DHQInfo_StaffResidence(IEnumerable<tbTHQ_DHQInfo_StaffResidence> objtbTHQ_DHQInfo_StaffResidence)
{
foreach (var item in objtbTHQ_DHQInfo_StaffResidence)
{
 _tbTHQ_DHQInfo_StaffResidenceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetbTHQ_DHQInfo_StaffResidence(tbTHQ_DHQInfo_StaffResidence objtbTHQ_DHQInfo_StaffResidence)
{
   _tbTHQ_DHQInfo_StaffResidenceRepository.Update(objtbTHQ_DHQInfo_StaffResidence);
   _unitOfWork.Commit();
 }
public void DeletetbTHQ_DHQInfo_StaffResidence(tbTHQ_DHQInfo_StaffResidence objtbTHQ_DHQInfo_StaffResidence)
{
    _tbTHQ_DHQInfo_StaffResidenceRepository.Delete(objtbTHQ_DHQInfo_StaffResidence);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbTHQ_DHQInfo_StaffResidenceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbTHQ_DHQInfo_StaffResidenceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbTHQ_DHQInfo_StaffResidenceRepository != null)
       {
           _tbTHQ_DHQInfo_StaffResidenceRepository.Dispose();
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
 ~tbTHQ_DHQInfo_StaffResidenceService()
 {
     Dispose();
 }
}
}
