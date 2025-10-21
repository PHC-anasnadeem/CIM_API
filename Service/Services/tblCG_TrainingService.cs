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
public class tblCG_TrainingService : ItblCG_TrainingService
{
private readonly ItblCG_TrainingRepository _tblCG_TrainingRepository;
private readonly IUnitofWork _unitOfWork;
public tblCG_TrainingService(ItblCG_TrainingRepository objtblCG_TrainingRepository, IUnitofWork unitOfWork)
{
 _tblCG_TrainingRepository = objtblCG_TrainingRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCG_TrainingService Members
public IEnumerable<tblCG_Training> GettblCG_Trainings()
{
 return _tblCG_TrainingRepository.GetAll();
}
public IQueryable<tblCG_Training> GettblCG_Trainings(Expression<Func<tblCG_Training, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCG_TrainingRepository.GetMany(where);
}
public tblCG_Training GettblCG_TrainingById(int id)
{
 return _tblCG_TrainingRepository.GetById(id);
}
public void InserttblCG_Training(tblCG_Training objtblCG_Training)
{
_tblCG_TrainingRepository.Add(objtblCG_Training);
_unitOfWork.Commit();
}
public void InsertBulktblCG_Training(IEnumerable<tblCG_Training> objtblCG_Training)
{
foreach (var item in objtblCG_Training)
{
 _tblCG_TrainingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCG_Training(tblCG_Training objtblCG_Training)
{
   _tblCG_TrainingRepository.Update(objtblCG_Training);
   _unitOfWork.Commit();
 }
public void DeletetblCG_Training(tblCG_Training objtblCG_Training)
{
    _tblCG_TrainingRepository.Delete(objtblCG_Training);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCG_TrainingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCG_TrainingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCG_TrainingRepository != null)
       {
           _tblCG_TrainingRepository.Dispose();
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
 ~tblCG_TrainingService()
 {
     Dispose();
 }
}
}
