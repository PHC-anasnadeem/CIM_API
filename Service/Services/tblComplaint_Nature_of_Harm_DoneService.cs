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
public class tblComplaint_Nature_of_Harm_DoneService : ItblComplaint_Nature_of_Harm_DoneService
{
private readonly ItblComplaint_Nature_of_Harm_DoneRepository _tblComplaint_Nature_of_Harm_DoneRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_Nature_of_Harm_DoneService(ItblComplaint_Nature_of_Harm_DoneRepository objtblComplaint_Nature_of_Harm_DoneRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_Nature_of_Harm_DoneRepository = objtblComplaint_Nature_of_Harm_DoneRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_Nature_of_Harm_DoneService Members
public IEnumerable<tblComplaint_Nature_of_Harm_Done> GettblComplaint_Nature_of_Harm_Dones()
{
 return _tblComplaint_Nature_of_Harm_DoneRepository.GetAll();
}
public IQueryable<tblComplaint_Nature_of_Harm_Done> GettblComplaint_Nature_of_Harm_Dones(Expression<Func<tblComplaint_Nature_of_Harm_Done, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_Nature_of_Harm_DoneRepository.GetMany(where);
}
public tblComplaint_Nature_of_Harm_Done GettblComplaint_Nature_of_Harm_DoneById(int id)
{
 return _tblComplaint_Nature_of_Harm_DoneRepository.GetById(id);
}
public void InserttblComplaint_Nature_of_Harm_Done(tblComplaint_Nature_of_Harm_Done objtblComplaint_Nature_of_Harm_Done)
{
_tblComplaint_Nature_of_Harm_DoneRepository.Add(objtblComplaint_Nature_of_Harm_Done);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_Nature_of_Harm_Done(IEnumerable<tblComplaint_Nature_of_Harm_Done> objtblComplaint_Nature_of_Harm_Done)
{
foreach (var item in objtblComplaint_Nature_of_Harm_Done)
{
 _tblComplaint_Nature_of_Harm_DoneRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_Nature_of_Harm_Done(tblComplaint_Nature_of_Harm_Done objtblComplaint_Nature_of_Harm_Done)
{
   _tblComplaint_Nature_of_Harm_DoneRepository.Update(objtblComplaint_Nature_of_Harm_Done);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_Nature_of_Harm_Done(tblComplaint_Nature_of_Harm_Done objtblComplaint_Nature_of_Harm_Done)
{
    _tblComplaint_Nature_of_Harm_DoneRepository.Delete(objtblComplaint_Nature_of_Harm_Done);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_Nature_of_Harm_DoneRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_Nature_of_Harm_DoneRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_Nature_of_Harm_DoneRepository != null)
       {
           _tblComplaint_Nature_of_Harm_DoneRepository.Dispose();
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
 ~tblComplaint_Nature_of_Harm_DoneService()
 {
     Dispose();
 }
}
}
