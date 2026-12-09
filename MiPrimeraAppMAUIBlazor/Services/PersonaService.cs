using System;
using System.Collections.Generic;
using System.Text;

namespace MiPrimeraAppMAUIBlazor.Services
{
    public class PersonaListCLS
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; } = "";
        public string Apmaterno { get; set; } = "";
        public string Appaterno { get; set; } = "";
    }

    public class PersonaService
    {

        private List<PersonaListCLS> lista;
        public PersonaService(){
            lista = new List<PersonaListCLS>();
            lista.Add(new PersonaListCLS { 
                IdPersona = 1, 
                Nombre = "Zoe", 
                Apmaterno = "Gonzalez", 
                Appaterno = "Perez",
                });

            lista.Add(new PersonaListCLS
            {
                IdPersona = 2,
                Nombre = "Josse",
                Apmaterno = "Navarro",
                Appaterno = "Perez",
            });
        }

        public async Task<List<PersonaListCLS>> listaPersona()
        {
            return lista;
        }
    }
}
