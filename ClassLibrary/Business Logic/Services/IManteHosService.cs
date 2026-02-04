using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ManteHos.Entities;


namespace ManteHos.Services
{
    public interface IManteHosService
    {
        void RemoveAllData();
        void Commit();

        // necesario para la inicialización de la BD
        void DBInitialization();


        void AddPart(Part part);
        void DeletePart(string partId);
        IEnumerable<Part> GetAllParts();


        // casos de uso

        void CreateWorkOrderIfNotExists(int incidentId);

        void FinishAssignment(int incidentId);

        void Login(string id, string password);
        Employee UserLogged();
       
        void Logout(bool confirmed);

        //CU 3
        void AddIncident(string department, string description, DateTime reportDate);

        //CU 4
        IEnumerable<Incident> GetPendingIncidents();
        void ReviewIncident(int incidentId, bool accepted, string areaName, Priority priority, string rejectionReason);

        //CU 5
        IEnumerable<Incident> GetAssignableIncidents();

        void AssignOperator(int incidentId, string operatorId, bool add);

        //CU 7
        IEnumerable<WorkOrder> GetPendingWorkOrders();
        void CloseWorkOrder(int workOrderId, string repairReport, DateTime closeDate);

        IEnumerable<Operator> GetAllOperators();

        IEnumerable<Area> GetAllAreas();

        Incident GetIncidentDetails(int id);
    }
}