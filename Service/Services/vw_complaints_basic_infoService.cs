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
public class vw_complaints_basic_infoService : Ivw_complaints_basic_infoService
{
private readonly Ivw_complaints_basic_infoRepository _vw_complaints_basic_infoRepository;
private readonly IUnitofWork _unitOfWork;
public vw_complaints_basic_infoService(Ivw_complaints_basic_infoRepository objvw_complaints_basic_infoRepository, IUnitofWork unitOfWork)
{
 _vw_complaints_basic_infoRepository = objvw_complaints_basic_infoRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_complaints_basic_infoService Members
public IEnumerable<vw_complaints_basic_info> Getvw_complaints_basic_infos()
{
 return _vw_complaints_basic_infoRepository.GetAll();
}
public IQueryable<vw_complaints_basic_info> Getvw_complaints_basic_infos(Expression<Func<vw_complaints_basic_info, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_complaints_basic_infoRepository.GetMany(where);
}
public vw_complaints_basic_info Getvw_complaints_basic_infoById(int id)
{
 return _vw_complaints_basic_infoRepository.GetById(id);
}
public void Insertvw_complaints_basic_info(vw_complaints_basic_info objvw_complaints_basic_info)
{
_vw_complaints_basic_infoRepository.Add(objvw_complaints_basic_info);
_unitOfWork.Commit();
}
public void InsertBulkvw_complaints_basic_info(IEnumerable<vw_complaints_basic_info> objvw_complaints_basic_info)
{
foreach (var item in objvw_complaints_basic_info)
{
 _vw_complaints_basic_infoRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_complaints_basic_info(vw_complaints_basic_info objvw_complaints_basic_info)
{
   _vw_complaints_basic_infoRepository.Update(objvw_complaints_basic_info);
   _unitOfWork.Commit();
 }
public void Deletevw_complaints_basic_info(vw_complaints_basic_info objvw_complaints_basic_info)
{
    _vw_complaints_basic_infoRepository.Delete(objvw_complaints_basic_info);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_complaints_basic_infoRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_complaints_basic_infoRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_complaints_basic_infoRepository != null)
       {
           _vw_complaints_basic_infoRepository.Dispose();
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
 ~vw_complaints_basic_infoService()
 {
     Dispose();
 }
}
}
