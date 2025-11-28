using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GestionCentroMedico
{
    public class Pacientes
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string DNI { get; set; }
        public string Genero { get; set; }
        public string Domicilio { get; set; }
        public string Email { get; set; }
        public int Edad { get; set; }
        public DateOnly FechaNacimiento { get; set; }
        public string NombreCompletoConID
        {
            get
            {
                return $"[{Id}] {Nombre} {Apellido}";
            }
        }

        public static class GestorPacientes
        {
            private const string rutaPacientes = "pacientes.json";
            private static List<Pacientes> _listPaciente = CargarPacientes();
            public static void GuardarPacientes()
            {
                string jsonString = JsonSerializer.Serialize(_listPaciente, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(rutaPacientes, jsonString);
            }
            public static List<Pacientes> CargarPacientes()
            {
                if (!File.Exists(rutaPacientes))
                {
                    return new List<Pacientes>();
                }
                string jsonString = File.ReadAllText(rutaPacientes);
                return JsonSerializer.Deserialize<List<Pacientes>>(jsonString) ?? new List<Pacientes>();
            }
            public static void AgregarPaciente(Pacientes nuevoPaciente)
            {
                int nuevoId = _listPaciente.Any() ? _listPaciente.Max(m => m.Id) + 1 : 1;
                nuevoPaciente.Id = nuevoId;
                _listPaciente.Add(nuevoPaciente);
                GuardarPacientes();
            }
            public static List<Pacientes> ObtenerPacientes()
            {
                return _listPaciente;
            }
            public static bool ModificarPaciente(Pacientes pacienteModificado)
            {
                var pacienteExistente = _listPaciente.FirstOrDefault(p => p.DNI == pacienteModificado.DNI);
                if (pacienteExistente != null)
                {
                    pacienteExistente.Nombre = pacienteModificado.Nombre;
                    pacienteExistente.Apellido = pacienteModificado.Apellido;
                    pacienteExistente.Genero = pacienteModificado.Genero;
                    pacienteExistente.Domicilio = pacienteModificado.Domicilio;
                    pacienteExistente.Email = pacienteModificado.Email;
                    pacienteExistente.Edad = pacienteModificado.Edad;
                    pacienteExistente.FechaNacimiento = pacienteModificado.FechaNacimiento;
                    GuardarPacientes();
                    return true;
                }
                return false;
            }
            public static bool EliminarPaciente(int Identificador)
            {
                int countAntes = _listPaciente.Count;
                _listPaciente.RemoveAll(p => p.Id == Identificador);
                if (countAntes > _listPaciente.Count)
                {
                    GuardarPacientes();
                    return true;
                }
                return false;
            }
        }
    }
}
