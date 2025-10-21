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
public class tblExpertOpinionService : ItblExpertOpinionService
{
private readonly ItblExpertOpinionRepository _tblExpertOpinionRepository;
private readonly IUnitofWork _unitOfWork;
public tblExpertOpinionService(ItblExpertOpinionRepository objtblExpertOpinionRepository, IUnitofWork unitOfWork)
{
 _tblExpertOpinionRepository = objtblExpertOpinionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblExpertOpinionService Members
public IEnumerable<tblExpertOpinion> GettblExpertOpinions()
{
 return _tblExpertOpinionRepository.GetAll();
}
public IQueryable<tblExpertOpinion> GettblExpertOpinions(Expression<Func<tblExpertOpinion, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblExpertOpinionRepository.GetMany(where);
}
public tblExpertOpinion GettblExpertOpinionById(int id)
{
 return _tblExpertOpinionRepository.GetById(id);
}
public void InserttblExpertOpinion(tblExpertOpinion objtblExpertOpinion)
{
_tblExpertOpinionRepository.Add(objtblExpertOpinion);
_unitOfWork.Commit();
}
public void InsertBulktblExpertOpinion(IEnumerable<tblExpertOpinion> objtblExpertOpinion)
{
foreach (var item in objtblExpertOpinion)
{
 _tblExpertOpinionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblExpertOpinion(tblExpertOpinion objtblExpertOpinion)
{
   _tblExpertOpinionRepository.Update(objtblExpertOpinion);
   _unitOfWork.Commit();
 }
public void DeletetblExpertOpinion(tblExpertOpinion objtblExpertOpinion)
{
    _tblExpertOpinionRepository.Delete(objtblExpertOpinion);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblExpertOpinionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblExpertOpinionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblExpertOpinionRepository != null)
       {
           _tblExpertOpinionRepository.Dispose();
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
 ~tblExpertOpinionService()
 {
     Dispose();
 }
}
}
