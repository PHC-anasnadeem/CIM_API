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
public class vw_GetCensus_History_PHC_DataService : Ivw_GetCensus_History_PHC_DataService
{
private readonly Ivw_GetCensus_History_PHC_DataRepository _vw_GetCensus_History_PHC_DataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensus_History_PHC_DataService(Ivw_GetCensus_History_PHC_DataRepository objvw_GetCensus_History_PHC_DataRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensus_History_PHC_DataRepository = objvw_GetCensus_History_PHC_DataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensus_History_PHC_DataService Members
public IEnumerable<vw_GetCensus_History_PHC_Data> Getvw_GetCensus_History_PHC_Datas()
{
 return _vw_GetCensus_History_PHC_DataRepository.GetAll();
}
public IQueryable<vw_GetCensus_History_PHC_Data> Getvw_GetCensus_History_PHC_Datas(Expression<Func<vw_GetCensus_History_PHC_Data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensus_History_PHC_DataRepository.GetMany(where);
}
public vw_GetCensus_History_PHC_Data Getvw_GetCensus_History_PHC_DataById(int id)
{
 return _vw_GetCensus_History_PHC_DataRepository.GetById(id);
}
public void Insertvw_GetCensus_History_PHC_Data(vw_GetCensus_History_PHC_Data objvw_GetCensus_History_PHC_Data)
{
_vw_GetCensus_History_PHC_DataRepository.Add(objvw_GetCensus_History_PHC_Data);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensus_History_PHC_Data(IEnumerable<vw_GetCensus_History_PHC_Data> objvw_GetCensus_History_PHC_Data)
{
foreach (var item in objvw_GetCensus_History_PHC_Data)
{
 _vw_GetCensus_History_PHC_DataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensus_History_PHC_Data(vw_GetCensus_History_PHC_Data objvw_GetCensus_History_PHC_Data)
{
   _vw_GetCensus_History_PHC_DataRepository.Update(objvw_GetCensus_History_PHC_Data);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensus_History_PHC_Data(vw_GetCensus_History_PHC_Data objvw_GetCensus_History_PHC_Data)
{
    _vw_GetCensus_History_PHC_DataRepository.Delete(objvw_GetCensus_History_PHC_Data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensus_History_PHC_DataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensus_History_PHC_DataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensus_History_PHC_DataRepository != null)
       {
           _vw_GetCensus_History_PHC_DataRepository.Dispose();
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
 ~vw_GetCensus_History_PHC_DataService()
 {
     Dispose();
 }
}
}
