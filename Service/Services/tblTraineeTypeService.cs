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
public class tblTraineeTypeService : ItblTraineeTypeService
{
private readonly ItblTraineeTypeRepository _tblTraineeTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblTraineeTypeService(ItblTraineeTypeRepository objtblTraineeTypeRepository, IUnitofWork unitOfWork)
{
 _tblTraineeTypeRepository = objtblTraineeTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTraineeTypeService Members
public IEnumerable<tblTraineeType> GettblTraineeTypes()
{
 return _tblTraineeTypeRepository.GetAll();
}
public IQueryable<tblTraineeType> GettblTraineeTypes(Expression<Func<tblTraineeType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTraineeTypeRepository.GetMany(where);
}
public tblTraineeType GettblTraineeTypeById(int id)
{
 return _tblTraineeTypeRepository.GetById(id);
}
public void InserttblTraineeType(tblTraineeType objtblTraineeType)
{
_tblTraineeTypeRepository.Add(objtblTraineeType);
_unitOfWork.Commit();
}
public void InsertBulktblTraineeType(IEnumerable<tblTraineeType> objtblTraineeType)
{
foreach (var item in objtblTraineeType)
{
 _tblTraineeTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTraineeType(tblTraineeType objtblTraineeType)
{
   _tblTraineeTypeRepository.Update(objtblTraineeType);
   _unitOfWork.Commit();
 }
public void DeletetblTraineeType(tblTraineeType objtblTraineeType)
{
    _tblTraineeTypeRepository.Delete(objtblTraineeType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTraineeTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTraineeTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTraineeTypeRepository != null)
       {
           _tblTraineeTypeRepository.Dispose();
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
 ~tblTraineeTypeService()
 {
     Dispose();
 }
}
}
