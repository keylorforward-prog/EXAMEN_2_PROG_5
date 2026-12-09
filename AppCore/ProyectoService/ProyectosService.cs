using System;
using System.Collections.Generic;
using System.Text;
using AppCore.Class;

//Keylor David Barrantes Montero 

namespace AppCore.Services
{
    public class ProyectoListCLS
    {
        public int IdProyecto { get; set; }
        public string Nombre { get; set; }
    }

    public class ProyectosService
    {
        private List<ProyectoListCLS> lista;

        public ProyectosService()
        {
            lista = new List<ProyectoListCLS>();
            lista.Add(new ProyectoListCLS { IdProyecto = 1, Nombre = "Rediseño Web Corporativo" });
            lista.Add(new ProyectoListCLS { IdProyecto = 2, Nombre = "Migración a la Nube" });
            lista.Add(new ProyectoListCLS { IdProyecto = 3, Nombre = "App Móvil de Ventas" });
            lista.Add(new ProyectoListCLS { IdProyecto = 4, Nombre = "Prueba" });  //
        }

        public List<ProyectoListCLS> ObtenerTodos()
        {
            return lista;
        }

        public Task Agregar(ProyectoListCLS proyecto)
        {
            proyecto.IdProyecto = lista.Count + 1;
            lista.Add(proyecto);
            return Task.CompletedTask;
        }
    }
}
// Recordar que este era el BK 