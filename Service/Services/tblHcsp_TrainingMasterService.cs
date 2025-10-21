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
public class tblHcsp_TrainingMasterService : ItblHcsp_TrainingMasterService
{
private readonly ItblHcsp_TrainingMasterRepository _tblHcsp_TrainingMasterRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_TrainingMasterService(ItblHcsp_TrainingMasterRepository objtblHcsp_TrainingMasterRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_TrainingMasterRepository = objtblHcsp_TrainingMasterRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_TrainingMasterService Members
public IEnumerable<tblHcsp_TrainingMaster> GettblHcsp_TrainingMasters()
{
 return _tblHcsp_TrainingMasterRepository.GetAll();
}
public IQueryable<tblHcsp_TrainingMaster> GettblHcsp_TrainingMasters(Expression<Func<tblHcsp_TrainingMaster, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_TrainingMasterRepository.GetMany(where);
}
public tblHcsp_TrainingMaster GettblHcsp_TrainingMasterById(int id)
{
 return _tblHcsp_TrainingMasterRepository.GetById(id);
}
public void InserttblHcsp_TrainingMaster(tblHcsp_TrainingMaster objtblHcsp_TrainingMaster)
{
_tblHcsp_TrainingMasterRepository.Add(objtblHcsp_TrainingMaster);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_TrainingMaster(IEnumerable<tblHcsp_TrainingMaster> objtblHcsp_TrainingMaster)
{
foreach (var item in objtblHcsp_TrainingMaster)
{
 _tblHcsp_TrainingMasterRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_TrainingMaster(tblHcsp_TrainingMaster objtblHcsp_TrainingMaster)
{
   _tblHcsp_TrainingMasterRepository.Update(objtblHcsp_TrainingMaster);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_TrainingMaster(tblHcsp_TrainingMaster objtblHcsp_TrainingMaster)
{
    _tblHcsp_TrainingMasterRepository.Delete(objtblHcsp_TrainingMaster);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_TrainingMasterRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_TrainingMasterRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_TrainingMasterRepository != null)
       {
           _tblHcsp_TrainingMasterRepository.Dispose();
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
 ~tblHcsp_TrainingMasterService()
 {
     Dispose();
 }
}
}
