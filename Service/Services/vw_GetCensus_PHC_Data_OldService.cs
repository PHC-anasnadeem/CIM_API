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
public class vw_GetCensus_PHC_Data_OldService : Ivw_GetCensus_PHC_Data_OldService
{
private readonly Ivw_GetCensus_PHC_Data_OldRepository _vw_GetCensus_PHC_Data_OldRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensus_PHC_Data_OldService(Ivw_GetCensus_PHC_Data_OldRepository objvw_GetCensus_PHC_Data_OldRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensus_PHC_Data_OldRepository = objvw_GetCensus_PHC_Data_OldRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensus_PHC_Data_OldService Members
public IEnumerable<vw_GetCensus_PHC_Data_Old> Getvw_GetCensus_PHC_Data_Olds()
{
 return _vw_GetCensus_PHC_Data_OldRepository.GetAll();
}
public IQueryable<vw_GetCensus_PHC_Data_Old> Getvw_GetCensus_PHC_Data_Olds(Expression<Func<vw_GetCensus_PHC_Data_Old, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensus_PHC_Data_OldRepository.GetMany(where);
}
public vw_GetCensus_PHC_Data_Old Getvw_GetCensus_PHC_Data_OldById(int id)
{
 return _vw_GetCensus_PHC_Data_OldRepository.GetById(id);
}
public void Insertvw_GetCensus_PHC_Data_Old(vw_GetCensus_PHC_Data_Old objvw_GetCensus_PHC_Data_Old)
{
_vw_GetCensus_PHC_Data_OldRepository.Add(objvw_GetCensus_PHC_Data_Old);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensus_PHC_Data_Old(IEnumerable<vw_GetCensus_PHC_Data_Old> objvw_GetCensus_PHC_Data_Old)
{
foreach (var item in objvw_GetCensus_PHC_Data_Old)
{
 _vw_GetCensus_PHC_Data_OldRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensus_PHC_Data_Old(vw_GetCensus_PHC_Data_Old objvw_GetCensus_PHC_Data_Old)
{
   _vw_GetCensus_PHC_Data_OldRepository.Update(objvw_GetCensus_PHC_Data_Old);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensus_PHC_Data_Old(vw_GetCensus_PHC_Data_Old objvw_GetCensus_PHC_Data_Old)
{
    _vw_GetCensus_PHC_Data_OldRepository.Delete(objvw_GetCensus_PHC_Data_Old);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensus_PHC_Data_OldRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensus_PHC_Data_OldRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensus_PHC_Data_OldRepository != null)
       {
           _vw_GetCensus_PHC_Data_OldRepository.Dispose();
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
 ~vw_GetCensus_PHC_Data_OldService()
 {
     Dispose();
 }
}
}
