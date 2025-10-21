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
public class tblHCSP_TraineeContactNumbersService : ItblHCSP_TraineeContactNumbersService
{
private readonly ItblHCSP_TraineeContactNumbersRepository _tblHCSP_TraineeContactNumbersRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_TraineeContactNumbersService(ItblHCSP_TraineeContactNumbersRepository objtblHCSP_TraineeContactNumbersRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_TraineeContactNumbersRepository = objtblHCSP_TraineeContactNumbersRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_TraineeContactNumbersService Members
public IEnumerable<tblHCSP_TraineeContactNumbers> GettblHCSP_TraineeContactNumberss()
{
 return _tblHCSP_TraineeContactNumbersRepository.GetAll();
}
public IQueryable<tblHCSP_TraineeContactNumbers> GettblHCSP_TraineeContactNumberss(Expression<Func<tblHCSP_TraineeContactNumbers, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_TraineeContactNumbersRepository.GetMany(where);
}
public tblHCSP_TraineeContactNumbers GettblHCSP_TraineeContactNumbersById(int id)
{
 return _tblHCSP_TraineeContactNumbersRepository.GetById(id);
}
public void InserttblHCSP_TraineeContactNumbers(tblHCSP_TraineeContactNumbers objtblHCSP_TraineeContactNumbers)
{
_tblHCSP_TraineeContactNumbersRepository.Add(objtblHCSP_TraineeContactNumbers);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_TraineeContactNumbers(IEnumerable<tblHCSP_TraineeContactNumbers> objtblHCSP_TraineeContactNumbers)
{
foreach (var item in objtblHCSP_TraineeContactNumbers)
{
 _tblHCSP_TraineeContactNumbersRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_TraineeContactNumbers(tblHCSP_TraineeContactNumbers objtblHCSP_TraineeContactNumbers)
{
   _tblHCSP_TraineeContactNumbersRepository.Update(objtblHCSP_TraineeContactNumbers);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_TraineeContactNumbers(tblHCSP_TraineeContactNumbers objtblHCSP_TraineeContactNumbers)
{
    _tblHCSP_TraineeContactNumbersRepository.Delete(objtblHCSP_TraineeContactNumbers);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_TraineeContactNumbersRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_TraineeContactNumbersRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_TraineeContactNumbersRepository != null)
       {
           _tblHCSP_TraineeContactNumbersRepository.Dispose();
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
 ~tblHCSP_TraineeContactNumbersService()
 {
     Dispose();
 }
}
}
