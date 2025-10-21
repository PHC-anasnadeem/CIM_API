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
public class tblHearing_ProsecutionService : ItblHearing_ProsecutionService
{
private readonly ItblHearing_ProsecutionRepository _tblHearing_ProsecutionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHearing_ProsecutionService(ItblHearing_ProsecutionRepository objtblHearing_ProsecutionRepository, IUnitofWork unitOfWork)
{
 _tblHearing_ProsecutionRepository = objtblHearing_ProsecutionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHearing_ProsecutionService Members
public IEnumerable<tblHearing_Prosecution> GettblHearing_Prosecutions()
{
 return _tblHearing_ProsecutionRepository.GetAll();
}
public IQueryable<tblHearing_Prosecution> GettblHearing_Prosecutions(Expression<Func<tblHearing_Prosecution, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHearing_ProsecutionRepository.GetMany(where);
}
public tblHearing_Prosecution GettblHearing_ProsecutionById(int id)
{
 return _tblHearing_ProsecutionRepository.GetById(id);
}
public void InserttblHearing_Prosecution(tblHearing_Prosecution objtblHearing_Prosecution)
{
_tblHearing_ProsecutionRepository.Add(objtblHearing_Prosecution);
_unitOfWork.Commit();
}
public void InsertBulktblHearing_Prosecution(IEnumerable<tblHearing_Prosecution> objtblHearing_Prosecution)
{
foreach (var item in objtblHearing_Prosecution)
{
 _tblHearing_ProsecutionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHearing_Prosecution(tblHearing_Prosecution objtblHearing_Prosecution)
{
   _tblHearing_ProsecutionRepository.Update(objtblHearing_Prosecution);
   _unitOfWork.Commit();
 }
public void DeletetblHearing_Prosecution(tblHearing_Prosecution objtblHearing_Prosecution)
{
    _tblHearing_ProsecutionRepository.Delete(objtblHearing_Prosecution);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHearing_ProsecutionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHearing_ProsecutionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHearing_ProsecutionRepository != null)
       {
           _tblHearing_ProsecutionRepository.Dispose();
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
 ~tblHearing_ProsecutionService()
 {
     Dispose();
 }
}
}
