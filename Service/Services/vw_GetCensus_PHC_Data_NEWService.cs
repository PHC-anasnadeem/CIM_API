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
public class vw_GetCensus_PHC_Data_NEWService : Ivw_GetCensus_PHC_Data_NEWService
{
private readonly Ivw_GetCensus_PHC_Data_NEWRepository _vw_GetCensus_PHC_Data_NEWRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensus_PHC_Data_NEWService(Ivw_GetCensus_PHC_Data_NEWRepository objvw_GetCensus_PHC_Data_NEWRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensus_PHC_Data_NEWRepository = objvw_GetCensus_PHC_Data_NEWRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensus_PHC_Data_NEWService Members
public IEnumerable<vw_GetCensus_PHC_Data_NEW> Getvw_GetCensus_PHC_Data_NEWs()
{
 return _vw_GetCensus_PHC_Data_NEWRepository.GetAll();
}
public IQueryable<vw_GetCensus_PHC_Data_NEW> Getvw_GetCensus_PHC_Data_NEWs(Expression<Func<vw_GetCensus_PHC_Data_NEW, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensus_PHC_Data_NEWRepository.GetMany(where);
}
public vw_GetCensus_PHC_Data_NEW Getvw_GetCensus_PHC_Data_NEWById(int id)
{
 return _vw_GetCensus_PHC_Data_NEWRepository.GetById(id);
}
public void Insertvw_GetCensus_PHC_Data_NEW(vw_GetCensus_PHC_Data_NEW objvw_GetCensus_PHC_Data_NEW)
{
_vw_GetCensus_PHC_Data_NEWRepository.Add(objvw_GetCensus_PHC_Data_NEW);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensus_PHC_Data_NEW(IEnumerable<vw_GetCensus_PHC_Data_NEW> objvw_GetCensus_PHC_Data_NEW)
{
foreach (var item in objvw_GetCensus_PHC_Data_NEW)
{
 _vw_GetCensus_PHC_Data_NEWRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensus_PHC_Data_NEW(vw_GetCensus_PHC_Data_NEW objvw_GetCensus_PHC_Data_NEW)
{
   _vw_GetCensus_PHC_Data_NEWRepository.Update(objvw_GetCensus_PHC_Data_NEW);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensus_PHC_Data_NEW(vw_GetCensus_PHC_Data_NEW objvw_GetCensus_PHC_Data_NEW)
{
    _vw_GetCensus_PHC_Data_NEWRepository.Delete(objvw_GetCensus_PHC_Data_NEW);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensus_PHC_Data_NEWRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensus_PHC_Data_NEWRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensus_PHC_Data_NEWRepository != null)
       {
           _vw_GetCensus_PHC_Data_NEWRepository.Dispose();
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
 ~vw_GetCensus_PHC_Data_NEWService()
 {
     Dispose();
 }
}
}
