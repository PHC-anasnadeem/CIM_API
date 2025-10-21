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
public class tblConfigurationService : ItblConfigurationService
{
private readonly ItblConfigurationRepository _tblConfigurationRepository;
private readonly IUnitofWork _unitOfWork;
public tblConfigurationService(ItblConfigurationRepository objtblConfigurationRepository, IUnitofWork unitOfWork)
{
 _tblConfigurationRepository = objtblConfigurationRepository;
 _unitOfWork = unitOfWork;
}
#region ItblConfigurationService Members
public IEnumerable<tblConfiguration> GettblConfigurations()
{
 return _tblConfigurationRepository.GetAll();
}
public IQueryable<tblConfiguration> GettblConfigurations(Expression<Func<tblConfiguration, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblConfigurationRepository.GetMany(where);
}
public tblConfiguration GettblConfigurationById(int id)
{
 return _tblConfigurationRepository.GetById(id);
}
public void InserttblConfiguration(tblConfiguration objtblConfiguration)
{
_tblConfigurationRepository.Add(objtblConfiguration);
_unitOfWork.Commit();
}
public void InsertBulktblConfiguration(IEnumerable<tblConfiguration> objtblConfiguration)
{
foreach (var item in objtblConfiguration)
{
 _tblConfigurationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblConfiguration(tblConfiguration objtblConfiguration)
{
   _tblConfigurationRepository.Update(objtblConfiguration);
   _unitOfWork.Commit();
 }
public void DeletetblConfiguration(tblConfiguration objtblConfiguration)
{
    _tblConfigurationRepository.Delete(objtblConfiguration);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblConfigurationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblConfigurationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblConfigurationRepository != null)
       {
           _tblConfigurationRepository.Dispose();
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
 ~tblConfigurationService()
 {
     Dispose();
 }
}
}
