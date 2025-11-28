using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace GestionCentroMedico
{
    public class Medicos
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int DNI { get; set; }
        public DateOnly FechaNacimiento { get; set; }
        public string Especialidad { get; set; }
        public string Matricula { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }

        public string NombreCompletoConID
        {
            get
            {
                return $"[{Id}] {Nombre} {Apellido}";
            }
        }
        public static class GestorMedicos
        {
            private const string rutaMedicos = "medicos.json";
            private static List<Medicos> _listaMedicos = CargarMedicos();
            public static void GuardarMedicos()
            {
                string jsonString = JsonSerializer.Serialize(_listaMedicos, new JsonSerializerOptions {WriteIndented = true});
                File.WriteAllText(rutaMedicos, jsonString);
            }
            public static List<Medicos> CargarMedicos()
            {
                if (!File.Exists(rutaMedicos))
                {
                    return new List<Medicos>();
                }
                string jsonString = File.ReadAllText(rutaMedicos);
                return JsonSerializer.Deserialize<List<Medicos>>(jsonString) ?? new List<Medicos>();
            }
            public static void AgregarMedico(Medicos nuevoMedico)
            {
               int nuevoId = _listaMedicos.Any() ? _listaMedicos.Max(m => m.Id) + 1 : 1;
               nuevoMedico.Id = nuevoId;
               _listaMedicos.Add(nuevoMedico);
                GuardarMedicos();
            }
            public static List<Medicos> ObtenerMedicos()
            {
                return _listaMedicos;
            }

            public static bool ModificarMedico(Medicos medicoModificado)
            {
                var medicoExistente = _listaMedicos.FirstOrDefault(m => m.Id == medicoModificado.Id);
                if (medicoExistente != null)
                {
                    medicoExistente.Nombre = medicoModificado.Nombre;
                    medicoExistente.Apellido = medicoModificado.Apellido;
                    medicoExistente.DNI = medicoModificado.DNI;
                    medicoExistente.FechaNacimiento = medicoModificado.FechaNacimiento;
                    medicoExistente.Especialidad = medicoModificado.Especialidad;
                    medicoExistente.Matricula = medicoModificado.Matricula;
                    medicoExistente.Email = medicoModificado.Email;
                    medicoExistente.Telefono = medicoModificado.Telefono;
                    GuardarMedicos();
                    return true;
                }
                return false;
            }
            public static bool EliminarMedico(int Identificador)
            {
                int countAntes = _listaMedicos.Count;
                _listaMedicos.RemoveAll(m => m.Id == Identificador);

                if (_listaMedicos.Count < countAntes)
                {
                    GuardarMedicos();
                    return true;
                }
                return false;
            }
        }
    }
}
