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
public class vw_GetAllUnRegisterDataFromCensusService : Ivw_GetAllUnRegisterDataFromCensusService
{
private readonly Ivw_GetAllUnRegisterDataFromCensusRepository _vw_GetAllUnRegisterDataFromCensusRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllUnRegisterDataFromCensusService(Ivw_GetAllUnRegisterDataFromCensusRepository objvw_GetAllUnRegisterDataFromCensusRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllUnRegisterDataFromCensusRepository = objvw_GetAllUnRegisterDataFromCensusRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllUnRegisterDataFromCensusService Members
public IEnumerable<vw_GetAllUnRegisterDataFromCensus> Getvw_GetAllUnRegisterDataFromCensuss()
{
 return _vw_GetAllUnRegisterDataFromCensusRepository.GetAll();
}
public IQueryable<vw_GetAllUnRegisterDataFromCensus> Getvw_GetAllUnRegisterDataFromCensuss(Expression<Func<vw_GetAllUnRegisterDataFromCensus, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllUnRegisterDataFromCensusRepository.GetMany(where);
}
public vw_GetAllUnRegisterDataFromCensus Getvw_GetAllUnRegisterDataFromCensusById(int id)
{
 return _vw_GetAllUnRegisterDataFromCensusRepository.GetById(id);
}
public void Insertvw_GetAllUnRegisterDataFromCensus(vw_GetAllUnRegisterDataFromCensus objvw_GetAllUnRegisterDataFromCensus)
{
_vw_GetAllUnRegisterDataFromCensusRepository.Add(objvw_GetAllUnRegisterDataFromCensus);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllUnRegisterDataFromCensus(IEnumerable<vw_GetAllUnRegisterDataFromCensus> objvw_GetAllUnRegisterDataFromCensus)
{
foreach (var item in objvw_GetAllUnRegisterDataFromCensus)
{
 _vw_GetAllUnRegisterDataFromCensusRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllUnRegisterDataFromCensus(vw_GetAllUnRegisterDataFromCensus objvw_GetAllUnRegisterDataFromCensus)
{
   _vw_GetAllUnRegisterDataFromCensusRepository.Update(objvw_GetAllUnRegisterDataFromCensus);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllUnRegisterDataFromCensus(vw_GetAllUnRegisterDataFromCensus objvw_GetAllUnRegisterDataFromCensus)
{
    _vw_GetAllUnRegisterDataFromCensusRepository.Delete(objvw_GetAllUnRegisterDataFromCensus);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllUnRegisterDataFromCensusRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllUnRegisterDataFromCensusRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllUnRegisterDataFromCensusRepository != null)
       {
           _vw_GetAllUnRegisterDataFromCensusRepository.Dispose();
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
 ~vw_GetAllUnRegisterDataFromCensusService()
 {
     Dispose();
 }
}
}
