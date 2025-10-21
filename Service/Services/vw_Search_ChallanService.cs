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
public class vw_Search_ChallanService : Ivw_Search_ChallanService
{
private readonly Ivw_Search_ChallanRepository _vw_Search_ChallanRepository;
private readonly IUnitofWork _unitOfWork;
public vw_Search_ChallanService(Ivw_Search_ChallanRepository objvw_Search_ChallanRepository, IUnitofWork unitOfWork)
{
 _vw_Search_ChallanRepository = objvw_Search_ChallanRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_Search_ChallanService Members
public IEnumerable<vw_Search_Challan> Getvw_Search_Challans()
{
 return _vw_Search_ChallanRepository.GetAll();
}
public IQueryable<vw_Search_Challan> Getvw_Search_Challans(Expression<Func<vw_Search_Challan, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_Search_ChallanRepository.GetMany(where);
}
public vw_Search_Challan Getvw_Search_ChallanById(int id)
{
 return _vw_Search_ChallanRepository.GetById(id);
}
public void Insertvw_Search_Challan(vw_Search_Challan objvw_Search_Challan)
{
_vw_Search_ChallanRepository.Add(objvw_Search_Challan);
_unitOfWork.Commit();
}
public void InsertBulkvw_Search_Challan(IEnumerable<vw_Search_Challan> objvw_Search_Challan)
{
foreach (var item in objvw_Search_Challan)
{
 _vw_Search_ChallanRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_Search_Challan(vw_Search_Challan objvw_Search_Challan)
{
   _vw_Search_ChallanRepository.Update(objvw_Search_Challan);
   _unitOfWork.Commit();
 }
public void Deletevw_Search_Challan(vw_Search_Challan objvw_Search_Challan)
{
    _vw_Search_ChallanRepository.Delete(objvw_Search_Challan);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_Search_ChallanRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_Search_ChallanRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_Search_ChallanRepository != null)
       {
           _vw_Search_ChallanRepository.Dispose();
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
 ~vw_Search_ChallanService()
 {
     Dispose();
 }
}
}
