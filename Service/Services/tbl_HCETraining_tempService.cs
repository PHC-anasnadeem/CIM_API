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
public class tbl_HCETraining_tempService : Itbl_HCETraining_tempService
{
private readonly Itbl_HCETraining_tempRepository _tbl_HCETraining_tempRepository;
private readonly IUnitofWork _unitOfWork;
public tbl_HCETraining_tempService(Itbl_HCETraining_tempRepository objtbl_HCETraining_tempRepository, IUnitofWork unitOfWork)
{
 _tbl_HCETraining_tempRepository = objtbl_HCETraining_tempRepository;
 _unitOfWork = unitOfWork;
}
#region Itbl_HCETraining_tempService Members
public IEnumerable<tbl_HCETraining_temp> Gettbl_HCETraining_temps()
{
 return _tbl_HCETraining_tempRepository.GetAll();
}
public IQueryable<tbl_HCETraining_temp> Gettbl_HCETraining_temps(Expression<Func<tbl_HCETraining_temp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbl_HCETraining_tempRepository.GetMany(where);
}
public tbl_HCETraining_temp Gettbl_HCETraining_tempById(int id)
{
 return _tbl_HCETraining_tempRepository.GetById(id);
}
public void Inserttbl_HCETraining_temp(tbl_HCETraining_temp objtbl_HCETraining_temp)
{
_tbl_HCETraining_tempRepository.Add(objtbl_HCETraining_temp);
_unitOfWork.Commit();
}
public void InsertBulktbl_HCETraining_temp(IEnumerable<tbl_HCETraining_temp> objtbl_HCETraining_temp)
{
foreach (var item in objtbl_HCETraining_temp)
{
 _tbl_HCETraining_tempRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatetbl_HCETraining_temp(tbl_HCETraining_temp objtbl_HCETraining_temp)
{
   _tbl_HCETraining_tempRepository.Update(objtbl_HCETraining_temp);
   _unitOfWork.Commit();
 }
public void Deletetbl_HCETraining_temp(tbl_HCETraining_temp objtbl_HCETraining_temp)
{
    _tbl_HCETraining_tempRepository.Delete(objtbl_HCETraining_temp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbl_HCETraining_tempRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbl_HCETraining_tempRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbl_HCETraining_tempRepository != null)
       {
           _tbl_HCETraining_tempRepository.Dispose();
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
 ~tbl_HCETraining_tempService()
 {
     Dispose();
 }
}
}
