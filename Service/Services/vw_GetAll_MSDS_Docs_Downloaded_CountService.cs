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
public class vw_GetAll_MSDS_Docs_Downloaded_CountService : Ivw_GetAll_MSDS_Docs_Downloaded_CountService
{
private readonly Ivw_GetAll_MSDS_Docs_Downloaded_CountRepository _vw_GetAll_MSDS_Docs_Downloaded_CountRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAll_MSDS_Docs_Downloaded_CountService(Ivw_GetAll_MSDS_Docs_Downloaded_CountRepository objvw_GetAll_MSDS_Docs_Downloaded_CountRepository, IUnitofWork unitOfWork)
{
 _vw_GetAll_MSDS_Docs_Downloaded_CountRepository = objvw_GetAll_MSDS_Docs_Downloaded_CountRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAll_MSDS_Docs_Downloaded_CountService Members
public IEnumerable<vw_GetAll_MSDS_Docs_Downloaded_Count> Getvw_GetAll_MSDS_Docs_Downloaded_Counts()
{
 return _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.GetAll();
}
public IQueryable<vw_GetAll_MSDS_Docs_Downloaded_Count> Getvw_GetAll_MSDS_Docs_Downloaded_Counts(Expression<Func<vw_GetAll_MSDS_Docs_Downloaded_Count, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.GetMany(where);
}
public vw_GetAll_MSDS_Docs_Downloaded_Count Getvw_GetAll_MSDS_Docs_Downloaded_CountById(int id)
{
 return _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.GetById(id);
}
public void Insertvw_GetAll_MSDS_Docs_Downloaded_Count(vw_GetAll_MSDS_Docs_Downloaded_Count objvw_GetAll_MSDS_Docs_Downloaded_Count)
{
_vw_GetAll_MSDS_Docs_Downloaded_CountRepository.Add(objvw_GetAll_MSDS_Docs_Downloaded_Count);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAll_MSDS_Docs_Downloaded_Count(IEnumerable<vw_GetAll_MSDS_Docs_Downloaded_Count> objvw_GetAll_MSDS_Docs_Downloaded_Count)
{
foreach (var item in objvw_GetAll_MSDS_Docs_Downloaded_Count)
{
 _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAll_MSDS_Docs_Downloaded_Count(vw_GetAll_MSDS_Docs_Downloaded_Count objvw_GetAll_MSDS_Docs_Downloaded_Count)
{
   _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.Update(objvw_GetAll_MSDS_Docs_Downloaded_Count);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAll_MSDS_Docs_Downloaded_Count(vw_GetAll_MSDS_Docs_Downloaded_Count objvw_GetAll_MSDS_Docs_Downloaded_Count)
{
    _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.Delete(objvw_GetAll_MSDS_Docs_Downloaded_Count);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAll_MSDS_Docs_Downloaded_CountRepository != null)
       {
           _vw_GetAll_MSDS_Docs_Downloaded_CountRepository.Dispose();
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
 ~vw_GetAll_MSDS_Docs_Downloaded_CountService()
 {
     Dispose();
 }
}
}
