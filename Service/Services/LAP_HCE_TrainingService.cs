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
public class LAP_HCE_TrainingService : ILAP_HCE_TrainingService
{
private readonly ILAP_HCE_TrainingRepository _LAP_HCE_TrainingRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_HCE_TrainingService(ILAP_HCE_TrainingRepository objLAP_HCE_TrainingRepository, IUnitofWork unitOfWork)
{
 _LAP_HCE_TrainingRepository = objLAP_HCE_TrainingRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_HCE_TrainingService Members
public IEnumerable<LAP_HCE_Training> GetLAP_HCE_Trainings()
{
 return _LAP_HCE_TrainingRepository.GetAll();
}
public IQueryable<LAP_HCE_Training> GetLAP_HCE_Trainings(Expression<Func<LAP_HCE_Training, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_HCE_TrainingRepository.GetMany(where);
}
public LAP_HCE_Training GetLAP_HCE_TrainingById(int id)
{
 return _LAP_HCE_TrainingRepository.GetById(id);
}
public void InsertLAP_HCE_Training(LAP_HCE_Training objLAP_HCE_Training)
{
_LAP_HCE_TrainingRepository.Add(objLAP_HCE_Training);
_unitOfWork.Commit();
}
public void InsertBulkLAP_HCE_Training(IEnumerable<LAP_HCE_Training> objLAP_HCE_Training)
{
foreach (var item in objLAP_HCE_Training)
{
 _LAP_HCE_TrainingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_HCE_Training(LAP_HCE_Training objLAP_HCE_Training)
{
   _LAP_HCE_TrainingRepository.Update(objLAP_HCE_Training);
   _unitOfWork.Commit();
 }
public void DeleteLAP_HCE_Training(LAP_HCE_Training objLAP_HCE_Training)
{
    _LAP_HCE_TrainingRepository.Delete(objLAP_HCE_Training);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_HCE_TrainingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_HCE_TrainingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_HCE_TrainingRepository != null)
       {
           _LAP_HCE_TrainingRepository.Dispose();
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
 ~LAP_HCE_TrainingService()
 {
     Dispose();
 }
}
}
