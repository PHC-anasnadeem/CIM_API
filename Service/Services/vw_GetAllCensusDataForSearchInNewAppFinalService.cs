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
public class vw_GetAllCensusDataForSearchInNewAppFinalService : Ivw_GetAllCensusDataForSearchInNewAppFinalService
{
private readonly Ivw_GetAllCensusDataForSearchInNewAppFinalRepository _vw_GetAllCensusDataForSearchInNewAppFinalRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllCensusDataForSearchInNewAppFinalService(Ivw_GetAllCensusDataForSearchInNewAppFinalRepository objvw_GetAllCensusDataForSearchInNewAppFinalRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllCensusDataForSearchInNewAppFinalRepository = objvw_GetAllCensusDataForSearchInNewAppFinalRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllCensusDataForSearchInNewAppFinalService Members
public IEnumerable<vw_GetAllCensusDataForSearchInNewAppFinal> Getvw_GetAllCensusDataForSearchInNewAppFinals()
{
 return _vw_GetAllCensusDataForSearchInNewAppFinalRepository.GetAll();
}
public IQueryable<vw_GetAllCensusDataForSearchInNewAppFinal> Getvw_GetAllCensusDataForSearchInNewAppFinals(Expression<Func<vw_GetAllCensusDataForSearchInNewAppFinal, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllCensusDataForSearchInNewAppFinalRepository.GetMany(where);
}
public vw_GetAllCensusDataForSearchInNewAppFinal Getvw_GetAllCensusDataForSearchInNewAppFinalById(int id)
{
 return _vw_GetAllCensusDataForSearchInNewAppFinalRepository.GetById(id);
}
public void Insertvw_GetAllCensusDataForSearchInNewAppFinal(vw_GetAllCensusDataForSearchInNewAppFinal objvw_GetAllCensusDataForSearchInNewAppFinal)
{
_vw_GetAllCensusDataForSearchInNewAppFinalRepository.Add(objvw_GetAllCensusDataForSearchInNewAppFinal);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllCensusDataForSearchInNewAppFinal(IEnumerable<vw_GetAllCensusDataForSearchInNewAppFinal> objvw_GetAllCensusDataForSearchInNewAppFinal)
{
foreach (var item in objvw_GetAllCensusDataForSearchInNewAppFinal)
{
 _vw_GetAllCensusDataForSearchInNewAppFinalRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllCensusDataForSearchInNewAppFinal(vw_GetAllCensusDataForSearchInNewAppFinal objvw_GetAllCensusDataForSearchInNewAppFinal)
{
   _vw_GetAllCensusDataForSearchInNewAppFinalRepository.Update(objvw_GetAllCensusDataForSearchInNewAppFinal);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllCensusDataForSearchInNewAppFinal(vw_GetAllCensusDataForSearchInNewAppFinal objvw_GetAllCensusDataForSearchInNewAppFinal)
{
    _vw_GetAllCensusDataForSearchInNewAppFinalRepository.Delete(objvw_GetAllCensusDataForSearchInNewAppFinal);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllCensusDataForSearchInNewAppFinalRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllCensusDataForSearchInNewAppFinalRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllCensusDataForSearchInNewAppFinalRepository != null)
       {
           _vw_GetAllCensusDataForSearchInNewAppFinalRepository.Dispose();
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
 ~vw_GetAllCensusDataForSearchInNewAppFinalService()
 {
     Dispose();
 }
}
}
