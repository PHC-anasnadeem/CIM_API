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
public class vw_GetCensusQuacksService : Ivw_GetCensusQuacksService
{
private readonly Ivw_GetCensusQuacksRepository _vw_GetCensusQuacksRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusQuacksService(Ivw_GetCensusQuacksRepository objvw_GetCensusQuacksRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensusQuacksRepository = objvw_GetCensusQuacksRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusQuacksService Members
public IEnumerable<vw_GetCensusQuacks> Getvw_GetCensusQuackss()
{
 return _vw_GetCensusQuacksRepository.GetAll();
}
public IQueryable<vw_GetCensusQuacks> Getvw_GetCensusQuackss(Expression<Func<vw_GetCensusQuacks, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusQuacksRepository.GetMany(where);
}
public vw_GetCensusQuacks Getvw_GetCensusQuacksById(int id)
{
 return _vw_GetCensusQuacksRepository.GetById(id);
}
public void Insertvw_GetCensusQuacks(vw_GetCensusQuacks objvw_GetCensusQuacks)
{
_vw_GetCensusQuacksRepository.Add(objvw_GetCensusQuacks);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusQuacks(IEnumerable<vw_GetCensusQuacks> objvw_GetCensusQuacks)
{
foreach (var item in objvw_GetCensusQuacks)
{
 _vw_GetCensusQuacksRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusQuacks(vw_GetCensusQuacks objvw_GetCensusQuacks)
{
   _vw_GetCensusQuacksRepository.Update(objvw_GetCensusQuacks);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusQuacks(vw_GetCensusQuacks objvw_GetCensusQuacks)
{
    _vw_GetCensusQuacksRepository.Delete(objvw_GetCensusQuacks);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusQuacksRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusQuacksRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusQuacksRepository != null)
       {
           _vw_GetCensusQuacksRepository.Dispose();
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
 ~vw_GetCensusQuacksService()
 {
     Dispose();
 }
}
}
