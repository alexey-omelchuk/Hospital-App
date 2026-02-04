using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using ManteHos.Entities;
using ManteHos.Persistence;
using System.Data.Entity;

namespace ManteHos.Services


{
    public class ManteHosService: IManteHosService
    {
        private readonly IDAL dal;
        private Employee loggedEmployee;

        public ManteHosService(IDAL dal)
        {
            this.dal = dal;
        }

        public IEnumerable<Part> GetAllParts()
        {
            return dal.GetAll<Part>();
        }

        public void DeletePart(string partId)
        {
            // buscar entidad
            Part part = dal.GetById<Part>(partId);

            // validar
            if (part == null) throw new ServiceException("La pieza no existe.");

            // borrar y commit
            dal.Delete<Part>(part);
            dal.Commit();
        }

        // borrar todo
        public void RemoveAllData()
        {
            dal.RemoveAllData();
        }

        // guarda todo lo que se ha hecho desde el ultimo commit
        public void Commit()
        {
            dal.Commit();
        }

        
        // inicializamos con ciertos datos
        public void DBInitialization()
        {
            RemoveAllData();

            // damos de alta ciertos datos
            Head head = new Head("Ibañez", "h1", "h1");
            AddPerson(head);
            Master tfmotu = new Master("Bárcenas", "m1", "m1");
            AddPerson(tfmotu);
            Master master2 = new Master("He-Man", "m2", "m2");
            AddPerson(master2);
            Master master3 = new Master("Picasso", "m3", "m3");
            AddPerson(master3);
            Operator op1 = new Operator("Pepe Gotera", "o1", "o1", Shift.Morning);
            AddPerson(op1);
            Operator op2 = new Operator("Otilio", "o2", "o2", Shift.Morning);
            AddPerson(op2);
            Operator op3 = new Operator("Rompetechos", "o3", "o3", Shift.Night);
            AddPerson(op3);

            Employee empleado1 = new Employee("Sacarino", "e1", "e1");
            AddPerson(empleado1);
            Employee empleado2 = new Employee("Pepe García", "e2", "e2");
            AddPerson(empleado2);

            Area a1 = new Area("Mecánica", tfmotu);
            AddArea(a1);
            Area a2 = new Area("Electricidad", master2);
            AddArea(a2);
            Area a3 = new Area("Pintura", master3);
            AddArea(a3);

            Part p1 = new Part("Esc50", 5, "Placa de escayola para techo", 1, "Placa de 50x30cms", 5);
            AddPart(p1);
            Part p2 = new Part("TM8", 3000, "Tornillo métrica 8", 100, "Tornillo", 0.01F);
            AddPart(p2);
            Part p3 = new Part("ClimaEst", 4, "Cristal Climalit de ventana estándar", 0, "Cristal 75x100cms", 200);
            AddPart(p3);

            // demo
            Employee e1 = dal.GetById<Employee>("e1"); 
            Area aElectricidad = dal.GetWhere<Area>(a => a.Name == "Electricidad").FirstOrDefault();
            Part tornillo = dal.GetWhere<Part>(p => p.Description.Contains("Tornillo")).FirstOrDefault();

            // validacion
            if (e1 != null && aElectricidad != null && tornillo != null && op1 != null)
            {
                // crear la Incidencia (ya cerrada por el maestro)
                Incident iTest = new Incident("Electricidad", "Prueba de Costes", DateTime.Now, e1);
                iTest.Status = ManteHos.Entities.Status.Pending;
                iTest.Area = aElectricidad;
                iTest.Priority = ManteHos.Entities.Priority.Medium;

                // crear la Orden de Trabajo
                WorkOrder woTest = new WorkOrder(DateTime.Now, iTest);
                iTest.WorkOrder = woTest; 

                // asignar operario
                woTest.AddOperator(op1);

                // añadir piezas (para calcular el coste)
                woTest.AddUsedPart(10, tornillo);
                woTest.AddUsedPart(5, p3);
                woTest.AddUsedPart(15, p1);

                // guardar
                dal.Insert<Incident>(iTest);
                dal.Commit();
            }

        }

        public void AddPerson(Employee person)
        {
            // restricción de id
            if (dal.GetById<Employee>(person.Id) == null)
            {
                dal.Insert<Employee>(person);
                dal.Commit();
            }
            else throw new ServiceException("Person with Id " + person.Id + " already exists.");
        }

        public void AddArea(Area area)
        {
            // restriccion nombre
            if (!dal.GetWhere<Area>(x => x.Name == area.Name).Any())
            {
                dal.Insert<Area>(area);
                dal.Commit();
            }
            else throw new ServiceException("Area with Name " + area.Name + " already exists.");
        }

        public void AddPart(Part part)
        {
            // restriccion con la descripcion
            if (!dal.GetWhere<Part>(x => x.Description == part.Description).Any())
            {
                dal.Insert<Part>(part);
                dal.Commit();
            }
            else throw new ServiceException("Part with Description " + part.Description + " already exists.");
        }


        #region Login
        public void Login(string id, string password)
        {
            // solo 1 logueado
            if (loggedEmployee != null)
                throw new ServiceException("Ya existe un usuario logueado.");

            // cogemos informacion
            Employee user = dal.GetById<Employee>(id);

            // login que no existe
            if (user == null)
            {
                throw new ServiceException("El usuario con ID '" + id + "' no existe.");
            }

            // password incorrecto
            if (user.Password != password)
            {
                throw new ServiceException("Contraseña incorrecta.");
            }

            // Se inicia una sesión
            loggedEmployee = user;
        }

       
        // devuelve el empleado que ha iniciado sesión.
        public Employee UserLogged()
        {
            return loggedEmployee;
        }

        #endregion

        #region Logout
        public void Logout(bool confirmed)
        {
            
            // validamos
            if (this.loggedEmployee == null)
            {
                return; 
            }

            
            if (!confirmed)
            {
                
                return;
            }

            //logout
            this.loggedEmployee = null;
        }
        #endregion

        #region AddIncident
        public void AddIncident(string department, string description, DateTime reportDate)
        {
            // cogemos usuario
            Employee reporter = UserLogged(); 

            // validamos
            if (reporter == null)
            {
                throw new ServiceException("Debe iniciar sesión para informar de una incidencia.");
            }

            // restriccioon
            if (string.IsNullOrWhiteSpace(department) || string.IsNullOrWhiteSpace(description))
            {
                throw new ServiceException("El departamento y la descripción no pueden estar vacíos.");
            }

            //creamos y añadimos
            Incident newIncident = new Incident(
                department,
                description,
                reportDate,  
                reporter
            );


            dal.Insert<Incident>(newIncident);
            dal.Commit();
        }

        #endregion

        #region RevisarIncidencia

        private Head CheckHeadLogged()
        {
            Employee user = UserLogged();

            if (user == null)
            {
                throw new ServiceException("El jefe de servicio debe iniciar sesión.");
            }
            // jefe de servicio hereda de empleado
            if (user is Head head)
            {
                return head;
            }
            throw new ServiceException("El usuario logueado no tiene el rol de Jefe de Servicio.");
        }

        public IEnumerable<Incident> GetPendingIncidents()
        {
            CheckHeadLogged(); 
            return dal.GetWhere<Incident>(i => i.Status == Status.Created);
        }

        public void ReviewIncident(int incidentId, bool accepted, string areaName, Priority priority, string rejectionReason)
        {
            CheckHeadLogged();

            // validar la ncidencia
            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null)
            {
                throw new ServiceException("La incidencia con ID " + incidentId + " no existe.");
            }
            // otra validacion por seguridad
            if (incident.Status != Status.Created)
            {
                throw new ServiceException("La incidencia ya fue procesada anteriormente.");
            }

            if (accepted)
            {
                // indicar area
                Area area = dal.GetWhere<Area>(a => a.Name == areaName).FirstOrDefault();

                // validacion
                if (area == null)
                {
                    throw new ServiceException("El Área '" + areaName + "' no existe.");
                }

                // almacenar informacion
                incident.Area = area;
                incident.Priority = priority; 
                incident.Status = Status.Accepted; 
            }
            else
            {
                // rechazar
                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    throw new ServiceException("Debe proporcionar una razón para el rechazo.");
                }

                // registramos
                incident.RejectionReason = rejectionReason;
                incident.Status = Status.Rejected; 
            }

             
            dal.Commit(); 
        }

        #endregion

        #region AsignarOrden

        private Master CheckMasterLogged()
        {
            Employee user = UserLogged();
            if (user == null)
            {
                throw new ServiceException("El maestro debe iniciar sesión.");
            }
            if (user is Master master)
            {
                return master;
            }
            throw new ServiceException("El usuario logueado no tiene el rol de Maestro de Área.");
        }

        public IEnumerable<Incident> GetAssignableIncidents()
        {
            // validacion por seguridad
            CheckMasterLogged();

            Employee currentEmployee = UserLogged();
            if (!(currentEmployee is Master)) throw new ServiceException("El usuario no es maestro.");

            // obtener el área del maestro
            Area masterArea = dal.GetWhere<Area>(a => a.Master.Id == currentEmployee.Id).FirstOrDefault();

            if (masterArea == null) return new List<Incident>();

            return dal.GetAll<Incident>()
                      .AsQueryable()                 
                      .Include(i => i.Area)          
                      .Include(i => i.WorkOrder)     
                      .Include(i => i.WorkOrder.Operators) 
                      .Where(i =>
                          i.Area.Id == masterArea.Id &&
                          (i.Status == Status.Accepted || i.Status == Status.InProgres || i.Status == Status.Pending) &&
                          (i.WorkOrder == null || i.WorkOrder.EndDate == null)
                      )
                      .ToList();
        }

        public void AssignOperator(int incidentId, string operatorId, bool add)
        {
            CheckMasterLogged();

            // obtener incidencia y operario
            Incident incident = dal.GetById<Incident>(incidentId);
            Operator op = dal.GetById<Operator>(operatorId);

            if (incident == null || op == null)
            {
                throw new ServiceException("Incidencia o Operario no encontrados.");
            }

            // verificamos que esté en un estado válido para asignar (Accepted o InProgress)
            if (incident.Status != Status.Accepted && incident.Status != Status.InProgres &&
                incident.Status != Status.Pending)
            {
                throw new ServiceException("Solo se pueden asignar operarios a incidencias en curso.");
            }

            // obtener WorkOrder
            WorkOrder wo = incident.WorkOrder;

           
            if (add)
            {
                if (wo.Operators.Any(existingOp => existingOp.Id == op.Id))
                {
                    throw new ServiceException("El operario ya está asignado a esta orden de trabajo.");
                }

                // añadimos
                wo.Operators.Add(op);
                op.WorkOrders.Add(wo);

                
            }
            else
            {
                // quitar

                // buscamos al operario en la lista de la orden
                Operator opInList = wo.Operators.FirstOrDefault(o => o.Id == op.Id);

                // validacion
                if (opInList == null) return;

                // borramos la relación 
                wo.Operators.Remove(opInList);

                WorkOrder woInList = op.WorkOrders.FirstOrDefault(w => w.Id == wo.Id);
                if (woInList != null)
                {
                    op.WorkOrders.Remove(woInList);
                }

                
            }

            // guardar cambios
            dal.Commit();
        }

        #endregion

        #region CerrarOrden
        private Operator CheckOperatorLogged()
        {
            Employee user = UserLogged();

            if (user == null)
            {
                throw new ServiceException("El operario debe iniciar sesión.");
            }
            // operario hereda de employee
            if (user is Operator op)
            {
                return op;
            }
            throw new ServiceException("El usuario logueado no tiene el rol de Operario.");
        }

        public IEnumerable<WorkOrder> GetPendingWorkOrders()
        {
            Operator op = CheckOperatorLogged();

            return dal.GetWhere<WorkOrder>(wo =>
                // validacion
                wo.Operators.Any(o => o.Id == op.Id) &&

                wo.EndDate == null &&

                wo.Incident.Status == Status.Pending
            );
        }

        public void CloseWorkOrder(int workOrderId, string repairReport, DateTime closeDate)
        {
            Operator actor = CheckOperatorLogged();

            // obtener workorder
            WorkOrder wo = dal.GetById<WorkOrder>(workOrderId);
            if (wo == null)
            {
                throw new ServiceException("Orden de trabajo con ID " + workOrderId + " no encontrada.");
            }

            if (wo.Operators.Count == 0)
            {
                throw new ServiceException("No se puede cerrar una orden sin operarios asignados.");
            }
            // validación de estado y autorización
            if (wo.EndDate != null)
            {
                throw new ServiceException("La orden de trabajo ya está cerrada.");
            }

            // que este asignado
            if (!wo.Operators.Contains(actor))
            {
                throw new ServiceException("La orden de trabajo no está asignada a este operario.");
            }

            // la pieza no debe de estar pendiente
            if (wo.UsedParts.Any(up => up.Needed))
            {
                throw new ServiceException("Quedan piezas pendientes por utilizar en esta orden. No se puede cerrar.");
            }

            float totalCost = wo.UsedParts.Sum(up => up.Part.UnitPrice * up.Quantity);
            wo.Incident.CostOfUsedParts = totalCost;

            // registrar cierre  
            wo.RepairReport = repairReport;
            wo.EndDate = closeDate;

            wo.Incident.Status = Status.Completed;

            //guardar
            dal.Commit();
        }

        #endregion

        public void CreateWorkOrderIfNotExists(int incidentId)
        {
            Incident incident = dal.GetById<Incident>(incidentId);
            if (incident == null) throw new ServiceException("Incidencia no encontrada.");

            // si ya tiene orden, no hacemos nada
            if (incident.WorkOrder != null) return;

            // si no tiene, la creamos vacía
            WorkOrder wo = new WorkOrder(DateTime.Now, incident);
            incident.WorkOrder = wo;

            incident.Status = Status.InProgres;

            dal.Insert<WorkOrder>(wo);
            dal.Commit();
        }

        public IEnumerable<Operator> GetAllOperators()
        {
            // usamos metodo de dal
            return dal.GetAll<Operator>();
        }

        public IEnumerable<Area> GetAllAreas()
        {
            return dal.GetAll<Area>();
        }

        public void FinishAssignment(int incidentId)
        {
            var incident = dal.GetById<Incident>(incidentId);
            if (incident == null) throw new ServiceException("Incidencia no encontrada");

            // validacon
            if (incident.WorkOrder == null) throw new ServiceException("No hay orden de trabajo para cerrar.");

            // cuando el maestro cierrar, pasa a estado pending
            incident.Status = Status.Pending;

            dal.Commit();
        }

        public Incident GetIncidentDetails(int id)
        {
            return dal.GetAll<Incident>().FirstOrDefault(x => x.Id == id);
        }


    }
}