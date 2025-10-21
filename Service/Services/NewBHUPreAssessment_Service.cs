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
public class NewBHUPreAssessment_Service : INewBHUPreAssessment_Service
{
private readonly INewBHUPreAssessment_Repository _NewBHUPreAssessment_Repository;
private readonly IUnitofWork _unitOfWork;
public NewBHUPreAssessment_Service(INewBHUPreAssessment_Repository objNewBHUPreAssessment_Repository, IUnitofWork unitOfWork)
{
 _NewBHUPreAssessment_Repository = objNewBHUPreAssessment_Repository;
 _unitOfWork = unitOfWork;
}
#region INewBHUPreAssessment_Service Members
public IEnumerable<NewBHUPreAssessment_> GetNewBHUPreAssessment_s()
{
 return _NewBHUPreAssessment_Repository.GetAll();
}
public IQueryable<NewBHUPreAssessment_> GetNewBHUPreAssessment_s(Expression<Func<NewBHUPreAssessment_, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _NewBHUPreAssessment_Repository.GetMany(where);
}
public NewBHUPreAssessment_ GetNewBHUPreAssessment_ById(int id)
{
 return _NewBHUPreAssessment_Repository.GetById(id);
}
public void InsertNewBHUPreAssessment_(NewBHUPreAssessment_ objNewBHUPreAssessment_)
{
_NewBHUPreAssessment_Repository.Add(objNewBHUPreAssessment_);
_unitOfWork.Commit();
}
public void InsertBulkNewBHUPreAssessment_(IEnumerable<NewBHUPreAssessment_> objNewBHUPreAssessment_)
{
foreach (var item in objNewBHUPreAssessment_)
{
 _NewBHUPreAssessment_Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateNewBHUPreAssessment_(NewBHUPreAssessment_ objNewBHUPreAssessment_)
{
   _NewBHUPreAssessment_Repository.Update(objNewBHUPreAssessment_);
   _unitOfWork.Commit();
 }
public void DeleteNewBHUPreAssessment_(NewBHUPreAssessment_ objNewBHUPreAssessment_)
{
    _NewBHUPreAssessment_Repository.Delete(objNewBHUPreAssessment_);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _NewBHUPreAssessment_Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _NewBHUPreAssessment_Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_NewBHUPreAssessment_Repository != null)
       {
           _NewBHUPreAssessment_Repository.Dispose();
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
 ~NewBHUPreAssessment_Service()
 {
     Dispose();
 }
}
}
