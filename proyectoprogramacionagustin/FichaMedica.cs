using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;


namespace GestionCentroMedico
{
    public class FichaMedica
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public string PacienteNombreCompleto { get; set; }
        public int MedicoId { get; set; }
        public string MedicoNombreCompleto { get; set; }
        public string MotivoConsulta { get; set; }
        public string Diagnostico { get; set; }
        public DateTime FechaConsulta { get; set; }
        public DateTime FechaHoraAtencion { get; set; } 
    }
    public static class GestorFichaMedicas
    {
        private const string rutaFicha = "Fichamedicas.json";
        private static List<FichaMedica> _listaFicha = CargarFicha();
        public static void GuardarFicha()
        {
            string jsonString = JsonSerializer.Serialize(_listaFicha, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(rutaFicha, jsonString);
        }
        public static List<FichaMedica> CargarFicha()
        {
            if (!File.Exists(rutaFicha))
            {
                return new List<FichaMedica>();
            }
            string jsonString = File.ReadAllText(rutaFicha);
            return JsonSerializer.Deserialize<List<FichaMedica>>(jsonString) ?? new List<FichaMedica>();
        }

        public static void AgregarFicha(FichaMedica nuevaCita)
        {
            int nuevoId = _listaFicha.Any() ? _listaFicha.Max(c => c.Id) + 1 : 1;
            nuevaCita.Id = nuevoId;

            _listaFicha.Add(nuevaCita);
            GuardarFicha(); 
        }
        public static List<FichaMedica> ObtenerTodas()
        {
            return _listaFicha;
        }
        public static FichaMedica ObtenerFichaPorId(int id)
        {
            return _listaFicha.FirstOrDefault(c => c.Id == id);
        }

        public static bool ModificarCita(FichaMedica citaModificada)
        {
            var citaExistente = _listaFicha.FirstOrDefault(c => c.Id == citaModificada.Id);

            if (citaExistente != null)
            { 
                citaExistente.PacienteId = citaModificada.PacienteId;
                citaExistente.PacienteNombreCompleto = citaModificada.PacienteNombreCompleto;
                citaExistente.MedicoId = citaModificada.MedicoId;
                citaExistente.MedicoNombreCompleto = citaModificada.MedicoNombreCompleto;
                citaExistente.MotivoConsulta = citaModificada.MotivoConsulta;
                citaExistente.Diagnostico = citaModificada.Diagnostico;
                citaExistente.FechaConsulta = citaModificada.FechaConsulta;

                GuardarFicha();
                return true;
            }
            return false;
        }
        public static bool EliminarFicha(int Identificador)
        {
            int countAntes = _listaFicha.Count;
            _listaFicha.RemoveAll(m => m.Id == Identificador);

            if (_listaFicha.Count < countAntes)
            {
                GuardarFicha();
                return true;
            }
            return false;
        }

    }
}