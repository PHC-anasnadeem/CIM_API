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
public class tblTrainingTypeService : ItblTrainingTypeService
{
private readonly ItblTrainingTypeRepository _tblTrainingTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblTrainingTypeService(ItblTrainingTypeRepository objtblTrainingTypeRepository, IUnitofWork unitOfWork)
{
 _tblTrainingTypeRepository = objtblTrainingTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTrainingTypeService Members
public IEnumerable<tblTrainingType> GettblTrainingTypes()
{
 return _tblTrainingTypeRepository.GetAll();
}
public IQueryable<tblTrainingType> GettblTrainingTypes(Expression<Func<tblTrainingType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTrainingTypeRepository.GetMany(where);
}
public tblTrainingType GettblTrainingTypeById(int id)
{
 return _tblTrainingTypeRepository.GetById(id);
}
public void InserttblTrainingType(tblTrainingType objtblTrainingType)
{
_tblTrainingTypeRepository.Add(objtblTrainingType);
_unitOfWork.Commit();
}
public void InsertBulktblTrainingType(IEnumerable<tblTrainingType> objtblTrainingType)
{
foreach (var item in objtblTrainingType)
{
 _tblTrainingTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTrainingType(tblTrainingType objtblTrainingType)
{
   _tblTrainingTypeRepository.Update(objtblTrainingType);
   _unitOfWork.Commit();
 }
public void DeletetblTrainingType(tblTrainingType objtblTrainingType)
{
    _tblTrainingTypeRepository.Delete(objtblTrainingType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTrainingTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTrainingTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTrainingTypeRepository != null)
       {
           _tblTrainingTypeRepository.Dispose();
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
 ~tblTrainingTypeService()
 {
     Dispose();
 }
}
}
