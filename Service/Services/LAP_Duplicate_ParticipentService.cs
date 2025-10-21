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
public class LAP_Duplicate_ParticipentService : ILAP_Duplicate_ParticipentService
{
private readonly ILAP_Duplicate_ParticipentRepository _LAP_Duplicate_ParticipentRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_Duplicate_ParticipentService(ILAP_Duplicate_ParticipentRepository objLAP_Duplicate_ParticipentRepository, IUnitofWork unitOfWork)
{
 _LAP_Duplicate_ParticipentRepository = objLAP_Duplicate_ParticipentRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_Duplicate_ParticipentService Members
public IEnumerable<LAP_Duplicate_Participent> GetLAP_Duplicate_Participents()
{
 return _LAP_Duplicate_ParticipentRepository.GetAll();
}
public IQueryable<LAP_Duplicate_Participent> GetLAP_Duplicate_Participents(Expression<Func<LAP_Duplicate_Participent, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_Duplicate_ParticipentRepository.GetMany(where);
}
public LAP_Duplicate_Participent GetLAP_Duplicate_ParticipentById(int id)
{
 return _LAP_Duplicate_ParticipentRepository.GetById(id);
}
public void InsertLAP_Duplicate_Participent(LAP_Duplicate_Participent objLAP_Duplicate_Participent)
{
_LAP_Duplicate_ParticipentRepository.Add(objLAP_Duplicate_Participent);
_unitOfWork.Commit();
}
public void InsertBulkLAP_Duplicate_Participent(IEnumerable<LAP_Duplicate_Participent> objLAP_Duplicate_Participent)
{
foreach (var item in objLAP_Duplicate_Participent)
{
 _LAP_Duplicate_ParticipentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_Duplicate_Participent(LAP_Duplicate_Participent objLAP_Duplicate_Participent)
{
   _LAP_Duplicate_ParticipentRepository.Update(objLAP_Duplicate_Participent);
   _unitOfWork.Commit();
 }
public void DeleteLAP_Duplicate_Participent(LAP_Duplicate_Participent objLAP_Duplicate_Participent)
{
    _LAP_Duplicate_ParticipentRepository.Delete(objLAP_Duplicate_Participent);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_Duplicate_ParticipentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_Duplicate_ParticipentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_Duplicate_ParticipentRepository != null)
       {
           _LAP_Duplicate_ParticipentRepository.Dispose();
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
 ~LAP_Duplicate_ParticipentService()
 {
     Dispose();
 }
}
}
