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
public interface ItblTHQ_DHQNonMedicalEquipmentService : IDisposable
{
 IEnumerable<tblTHQ_DHQNonMedicalEquipment> GettblTHQ_DHQNonMedicalEquipments();
IQueryable<tblTHQ_DHQNonMedicalEquipment> GettblTHQ_DHQNonMedicalEquipments(Expression<Func<tblTHQ_DHQNonMedicalEquipment, bool>> where);
tblTHQ_DHQNonMedicalEquipment GettblTHQ_DHQNonMedicalEquipmentById(int id);
void InserttblTHQ_DHQNonMedicalEquipment(tblTHQ_DHQNonMedicalEquipment objtblTHQ_DHQNonMedicalEquipment);
void InsertBulktblTHQ_DHQNonMedicalEquipment(IEnumerable<tblTHQ_DHQNonMedicalEquipment> objtblTHQ_DHQNonMedicalEquipment);
void UpdatetblTHQ_DHQNonMedicalEquipment(tblTHQ_DHQNonMedicalEquipment objtblTHQ_DHQNonMedicalEquipment);
void DeletetblTHQ_DHQNonMedicalEquipment(tblTHQ_DHQNonMedicalEquipment objtblTHQ_DHQNonMedicalEquipment);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
