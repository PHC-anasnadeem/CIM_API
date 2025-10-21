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
public class tblHcsp_TrainingService : ItblHcsp_TrainingService
{
private readonly ItblHcsp_TrainingRepository _tblHcsp_TrainingRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_TrainingService(ItblHcsp_TrainingRepository objtblHcsp_TrainingRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_TrainingRepository = objtblHcsp_TrainingRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_TrainingService Members
public IEnumerable<tblHcsp_Training> GettblHcsp_Trainings()
{
 return _tblHcsp_TrainingRepository.GetAll();
}
public IQueryable<tblHcsp_Training> GettblHcsp_Trainings(Expression<Func<tblHcsp_Training, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_TrainingRepository.GetMany(where);
}
public tblHcsp_Training GettblHcsp_TrainingById(int id)
{
 return _tblHcsp_TrainingRepository.GetById(id);
}
public void InserttblHcsp_Training(tblHcsp_Training objtblHcsp_Training)
{
_tblHcsp_TrainingRepository.Add(objtblHcsp_Training);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_Training(IEnumerable<tblHcsp_Training> objtblHcsp_Training)
{
foreach (var item in objtblHcsp_Training)
{
 _tblHcsp_TrainingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_Training(tblHcsp_Training objtblHcsp_Training)
{
   _tblHcsp_TrainingRepository.Update(objtblHcsp_Training);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_Training(tblHcsp_Training objtblHcsp_Training)
{
    _tblHcsp_TrainingRepository.Delete(objtblHcsp_Training);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_TrainingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_TrainingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_TrainingRepository != null)
       {
           _tblHcsp_TrainingRepository.Dispose();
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
 ~tblHcsp_TrainingService()
 {
     Dispose();
 }
}
}
