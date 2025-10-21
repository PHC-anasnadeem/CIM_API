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
public class tblTHQ_DHQStaffResidenceService : ItblTHQ_DHQStaffResidenceService
{
private readonly ItblTHQ_DHQStaffResidenceRepository _tblTHQ_DHQStaffResidenceRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQStaffResidenceService(ItblTHQ_DHQStaffResidenceRepository objtblTHQ_DHQStaffResidenceRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQStaffResidenceRepository = objtblTHQ_DHQStaffResidenceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQStaffResidenceService Members
public IEnumerable<tblTHQ_DHQStaffResidence> GettblTHQ_DHQStaffResidences()
{
 return _tblTHQ_DHQStaffResidenceRepository.GetAll();
}
public IQueryable<tblTHQ_DHQStaffResidence> GettblTHQ_DHQStaffResidences(Expression<Func<tblTHQ_DHQStaffResidence, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQStaffResidenceRepository.GetMany(where);
}
public tblTHQ_DHQStaffResidence GettblTHQ_DHQStaffResidenceById(int id)
{
 return _tblTHQ_DHQStaffResidenceRepository.GetById(id);
}
public void InserttblTHQ_DHQStaffResidence(tblTHQ_DHQStaffResidence objtblTHQ_DHQStaffResidence)
{
_tblTHQ_DHQStaffResidenceRepository.Add(objtblTHQ_DHQStaffResidence);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQStaffResidence(IEnumerable<tblTHQ_DHQStaffResidence> objtblTHQ_DHQStaffResidence)
{
foreach (var item in objtblTHQ_DHQStaffResidence)
{
 _tblTHQ_DHQStaffResidenceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQStaffResidence(tblTHQ_DHQStaffResidence objtblTHQ_DHQStaffResidence)
{
   _tblTHQ_DHQStaffResidenceRepository.Update(objtblTHQ_DHQStaffResidence);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQStaffResidence(tblTHQ_DHQStaffResidence objtblTHQ_DHQStaffResidence)
{
    _tblTHQ_DHQStaffResidenceRepository.Delete(objtblTHQ_DHQStaffResidence);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQStaffResidenceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQStaffResidenceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQStaffResidenceRepository != null)
       {
           _tblTHQ_DHQStaffResidenceRepository.Dispose();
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
 ~tblTHQ_DHQStaffResidenceService()
 {
     Dispose();
 }
}
}
