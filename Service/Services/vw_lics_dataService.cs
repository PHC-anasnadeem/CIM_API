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
public class vw_lics_dataService : Ivw_lics_dataService
{
private readonly Ivw_lics_dataRepository _vw_lics_dataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_lics_dataService(Ivw_lics_dataRepository objvw_lics_dataRepository, IUnitofWork unitOfWork)
{
 _vw_lics_dataRepository = objvw_lics_dataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_lics_dataService Members
public IEnumerable<vw_lics_data> Getvw_lics_datas()
{
 return _vw_lics_dataRepository.GetAll();
}
public IQueryable<vw_lics_data> Getvw_lics_datas(Expression<Func<vw_lics_data, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_lics_dataRepository.GetMany(where);
}
public vw_lics_data Getvw_lics_dataById(int id)
{
 return _vw_lics_dataRepository.GetById(id);
}
public void Insertvw_lics_data(vw_lics_data objvw_lics_data)
{
_vw_lics_dataRepository.Add(objvw_lics_data);
_unitOfWork.Commit();
}
public void InsertBulkvw_lics_data(IEnumerable<vw_lics_data> objvw_lics_data)
{
foreach (var item in objvw_lics_data)
{
 _vw_lics_dataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_lics_data(vw_lics_data objvw_lics_data)
{
   _vw_lics_dataRepository.Update(objvw_lics_data);
   _unitOfWork.Commit();
 }
public void Deletevw_lics_data(vw_lics_data objvw_lics_data)
{
    _vw_lics_dataRepository.Delete(objvw_lics_data);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_lics_dataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_lics_dataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_lics_dataRepository != null)
       {
           _vw_lics_dataRepository.Dispose();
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
 ~vw_lics_dataService()
 {
     Dispose();
 }
}
}
