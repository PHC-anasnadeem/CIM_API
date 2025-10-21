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
public class cmpt_ref_statusService : Icmpt_ref_statusService
{
private readonly Icmpt_ref_statusRepository _cmpt_ref_statusRepository;
private readonly IUnitofWork _unitOfWork;
public cmpt_ref_statusService(Icmpt_ref_statusRepository objcmpt_ref_statusRepository, IUnitofWork unitOfWork)
{
 _cmpt_ref_statusRepository = objcmpt_ref_statusRepository;
 _unitOfWork = unitOfWork;
}
#region Icmpt_ref_statusService Members
public IEnumerable<cmpt_ref_status> Getcmpt_ref_statuss()
{
 return _cmpt_ref_statusRepository.GetAll();
}
public IQueryable<cmpt_ref_status> Getcmpt_ref_statuss(Expression<Func<cmpt_ref_status, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _cmpt_ref_statusRepository.GetMany(where);
}
public cmpt_ref_status Getcmpt_ref_statusById(int id)
{
 return _cmpt_ref_statusRepository.GetById(id);
}
public void Insertcmpt_ref_status(cmpt_ref_status objcmpt_ref_status)
{
_cmpt_ref_statusRepository.Add(objcmpt_ref_status);
_unitOfWork.Commit();
}
public void InsertBulkcmpt_ref_status(IEnumerable<cmpt_ref_status> objcmpt_ref_status)
{
foreach (var item in objcmpt_ref_status)
{
 _cmpt_ref_statusRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatecmpt_ref_status(cmpt_ref_status objcmpt_ref_status)
{
   _cmpt_ref_statusRepository.Update(objcmpt_ref_status);
   _unitOfWork.Commit();
 }
public void Deletecmpt_ref_status(cmpt_ref_status objcmpt_ref_status)
{
    _cmpt_ref_statusRepository.Delete(objcmpt_ref_status);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _cmpt_ref_statusRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _cmpt_ref_statusRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_cmpt_ref_statusRepository != null)
       {
           _cmpt_ref_statusRepository.Dispose();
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
 ~cmpt_ref_statusService()
 {
     Dispose();
 }
}
}
