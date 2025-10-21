using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItbTHQ_DHQInfo_NonMedicalEquipmentService : IDisposable
{
 IEnumerable<tbTHQ_DHQInfo_NonMedicalEquipment> GettbTHQ_DHQInfo_NonMedicalEquipments();
IQueryable<tbTHQ_DHQInfo_NonMedicalEquipment> GettbTHQ_DHQInfo_NonMedicalEquipments(Expression<Func<tbTHQ_DHQInfo_NonMedicalEquipment, bool>> where);
tbTHQ_DHQInfo_NonMedicalEquipment GettbTHQ_DHQInfo_NonMedicalEquipmentById(int id);
void InserttbTHQ_DHQInfo_NonMedicalEquipment(tbTHQ_DHQInfo_NonMedicalEquipment objtbTHQ_DHQInfo_NonMedicalEquipment);
void InsertBulktbTHQ_DHQInfo_NonMedicalEquipment(IEnumerable<tbTHQ_DHQInfo_NonMedicalEquipment> objtbTHQ_DHQInfo_NonMedicalEquipment);
void UpdatetbTHQ_DHQInfo_NonMedicalEquipment(tbTHQ_DHQInfo_NonMedicalEquipment objtbTHQ_DHQInfo_NonMedicalEquipment);
void DeletetbTHQ_DHQInfo_NonMedicalEquipment(tbTHQ_DHQInfo_NonMedicalEquipment objtbTHQ_DHQInfo_NonMedicalEquipment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
