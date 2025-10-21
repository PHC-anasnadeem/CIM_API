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
public class tblGenerateSummonService : ItblGenerateSummonService
{
private readonly ItblGenerateSummonRepository _tblGenerateSummonRepository;
private readonly IUnitofWork _unitOfWork;
public tblGenerateSummonService(ItblGenerateSummonRepository objtblGenerateSummonRepository, IUnitofWork unitOfWork)
{
 _tblGenerateSummonRepository = objtblGenerateSummonRepository;
 _unitOfWork = unitOfWork;
}
#region ItblGenerateSummonService Members
public IEnumerable<tblGenerateSummon> GettblGenerateSummons()
{
 return _tblGenerateSummonRepository.GetAll();
}
public IQueryable<tblGenerateSummon> GettblGenerateSummons(Expression<Func<tblGenerateSummon, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblGenerateSummonRepository.GetMany(where);
}
public tblGenerateSummon GettblGenerateSummonById(int id)
{
 return _tblGenerateSummonRepository.GetById(id);
}
public void InserttblGenerateSummon(tblGenerateSummon objtblGenerateSummon)
{
_tblGenerateSummonRepository.Add(objtblGenerateSummon);
_unitOfWork.Commit();
}
public void InsertBulktblGenerateSummon(IEnumerable<tblGenerateSummon> objtblGenerateSummon)
{
foreach (var item in objtblGenerateSummon)
{
 _tblGenerateSummonRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblGenerateSummon(tblGenerateSummon objtblGenerateSummon)
{
   _tblGenerateSummonRepository.Update(objtblGenerateSummon);
   _unitOfWork.Commit();
 }
public void DeletetblGenerateSummon(tblGenerateSummon objtblGenerateSummon)
{
    _tblGenerateSummonRepository.Delete(objtblGenerateSummon);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblGenerateSummonRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblGenerateSummonRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblGenerateSummonRepository != null)
       {
           _tblGenerateSummonRepository.Dispose();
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
 ~tblGenerateSummonService()
 {
     Dispose();
 }
}
}
