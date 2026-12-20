using System;
using System.Collections.Generic;
using System.Linq;
using CatalogNoteUniversitar.Data;
using CatalogNoteUniversitar.Models;

namespace CatalogNoteUniversitar.Services
{
    public class CatalogService
    {
        private readonly JsonDataManager _dataManager;

        public CatalogService()
        {
            _dataManager = new JsonDataManager();
        }
        public List<Student> GetAllStudents()
        {
            return _dataManager.LoadStudents();
        }

        public Student GetStudentById(Guid id)
        {
            return _dataManager.LoadStudents().FirstOrDefault(s => s.Id == id);
        }

        public void AddStudent(Student student)
        {

            if (string.IsNullOrWhiteSpace(student.Nume))
                throw new ArgumentException("Numele studentului este obligatoriu.");
            if (string.IsNullOrWhiteSpace(student.Prenume))
                throw new ArgumentException("Prenumele studentului este obligatoriu.");
            if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains("@"))
                throw new ArgumentException("Emailul studentului este invalid.");
            if (string.IsNullOrWhiteSpace(student.Grupa))
                throw new ArgumentException("Grupa studentului este obligatorie.");

            _dataManager.AddStudent(student);
        }

        public void UpdateStudent(Student student)
        {
            if (student.Id == Guid.Empty)
                throw new ArgumentException("ID-ul studentului nu poate fi gol pentru actualizare.");
            if (string.IsNullOrWhiteSpace(student.Nume))
                throw new ArgumentException("Numele studentului este obligatoriu.");
            if (string.IsNullOrWhiteSpace(student.Prenume))
                throw new ArgumentException("Prenumele studentului este obligatoriu.");
            if (string.IsNullOrWhiteSpace(student.Email) || !student.Email.Contains("@"))
                throw new ArgumentException("Emailul studentului este invalid.");
            if (string.IsNullOrWhiteSpace(student.Grupa))
                throw new ArgumentException("Grupa studentului este obligatorie.");

            _dataManager.UpdateStudent(student);
        }

        public void DeleteStudent(Guid id)
        {
            _dataManager.DeleteStudent(id);
        }

        public List<Disciplina> GetAllDiscipline()
        {
            return _dataManager.LoadDiscipline();
        }

        public Disciplina GetDisciplinaById(Guid id)
        {
            return _dataManager.LoadDiscipline().FirstOrDefault(d => d.Id == id);
        }

        public void AddDisciplina(Disciplina disciplina)
        {
            if (string.IsNullOrWhiteSpace(disciplina.Nume))
                throw new ArgumentException("Numele disciplinei este obligatoriu.");
            if (string.IsNullOrWhiteSpace(disciplina.Acronim))
                throw new ArgumentException("Acronimul disciplinei este obligatoriu.");
            if (string.IsNullOrWhiteSpace(disciplina.TipEvaluare) || !(disciplina.TipEvaluare == "Examen" || disciplina.TipEvaluare == "Colocviu"))
                throw new ArgumentException("Tipul de evaluare trebuie să fie 'Examen' sau 'Colocviu'.");

            _dataManager.AddDisciplina(disciplina);
        }

        public void UpdateDisciplina(Disciplina disciplina)
        {
            if (disciplina.Id == Guid.Empty)
                throw new ArgumentException("ID-ul disciplinei nu poate fi gol pentru actualizare.");
            if (string.IsNullOrWhiteSpace(disciplina.Nume))
                throw new ArgumentException("Numele disciplinei este obligatoriu.");
            if (string.IsNullOrWhiteSpace(disciplina.Acronim))
                throw new ArgumentException("Acronimul disciplinei este obligatoriu.");
            if (string.IsNullOrWhiteSpace(disciplina.TipEvaluare) || !(disciplina.TipEvaluare == "Examen" || disciplina.TipEvaluare == "Colocviu"))
                throw new ArgumentException("Tipul de evaluare trebuie să fie 'Examen' sau 'Colocviu'.");

            _dataManager.UpdateDisciplina(disciplina);
        }

        public void DeleteDisciplina(Guid id)
        {
            _dataManager.DeleteDisciplina(id);
        }

        public List<Nota> GetAllNotes()
        {

            var notes = _dataManager.LoadNotes();
            var students = _dataManager.LoadStudents();
            var discipline = _dataManager.LoadDiscipline();

            foreach (var nota in notes)
            {
                nota.Student = students.FirstOrDefault(s => s.Id == nota.StudentId);
                nota.Disciplina = discipline.FirstOrDefault(d => d.Id == nota.DisciplinaId);
            }
            return notes;
        }

        public Nota GetNotaById(Guid id)
        {
            var nota = _dataManager.LoadNotes().FirstOrDefault(n => n.Id == id);
            if (nota != null)
            {
                var students = _dataManager.LoadStudents();
                var discipline = _dataManager.LoadDiscipline();
                nota.Student = students.FirstOrDefault(s => s.Id == nota.StudentId);
                nota.Disciplina = discipline.FirstOrDefault(d => d.Id == nota.DisciplinaId);
            }
            return nota;
        }

        public void AddNota(Nota nota)
        {

            if (nota.StudentId == Guid.Empty)
                throw new ArgumentException("Trebuie selectat un student.");
            if (nota.DisciplinaId == Guid.Empty)
                throw new ArgumentException("Trebuie selectată o disciplină.");
            if (nota.ValoareNota < 1 || nota.ValoareNota > 10)
                throw new ArgumentException("Nota trebuie să fie între 1 și 10.");

            if (GetStudentById(nota.StudentId) == null)
                throw new ArgumentException("Studentul selectat nu există.");
            if (GetDisciplinaById(nota.DisciplinaId) == null)
                throw new ArgumentException("Disciplina selectată nu există.");

            _dataManager.AddNota(nota);
        }

        public void UpdateNota(Nota nota)
        {
            if (nota.Id == Guid.Empty)
                throw new ArgumentException("ID-ul notei nu poate fi gol pentru actualizare.");
            if (nota.ValoareNota < 1 || nota.ValoareNota > 10)
                throw new ArgumentException("Nota trebuie să fie între 1 și 10.");

            _dataManager.UpdateNota(nota);
        }

        public void DeleteNota(Guid id)
        {
            _dataManager.DeleteNota(id);
        }


        public List<Nota> GetNotesByStudent(Guid studentId)
        {
            return GetAllNotes().Where(n => n.StudentId == studentId).ToList();
        }

        public List<Nota> GetNotesByDisciplina(Guid disciplinaId)
        {
            return GetAllNotes().Where(n => n.DisciplinaId == disciplinaId).ToList();
        }

        public double CalculateStudentAverage(Guid studentId)
        {
            var notes = GetNotesByStudent(studentId);
            if (!notes.Any()) return 0.0;
            return notes.Average(n => n.ValoareNota);
        }

        public string GetStudentAcademicStatusForDisciplina(Guid studentId, Guid disciplinaId)
        {
            var notesForDiscipline = GetNotesByStudent(studentId)
                                      .Where(n => n.DisciplinaId == disciplinaId)
                                      .ToList();
            if (!notesForDiscipline.Any()) return "N/A (Fără note)";
            if (notesForDiscipline.Any(n => n.ValoareNota >= 5))
                return "Promovat";
            else
                return "Nepromovat";
        }

        public void ExportCatalogToCsv(string filePath)
        {
            var allNotes = GetAllNotes();
            using (var writer = new System.IO.StreamWriter(filePath))
            {

                writer.WriteLine("StudentNume,StudentPrenume,Grupa,DisciplinaNume,AcronimDisciplina,TipEvaluare,Nota,DataNotarii,StatutPromovare");

                foreach (var nota in allNotes)
                {
                    string statut = GetStudentAcademicStatusForDisciplina(nota.StudentId, nota.DisciplinaId);
                    writer.WriteLine($"{EscapeCsvField(nota.Student?.Nume)}," +
                                     $"{EscapeCsvField(nota.Student?.Prenume)}," +
                                     $"{EscapeCsvField(nota.Student?.Grupa)}," +
                                     $"{EscapeCsvField(nota.Disciplina?.Nume)}," +
                                     $"{EscapeCsvField(nota.Disciplina?.Acronim)}," +
                                     $"{EscapeCsvField(nota.Disciplina?.TipEvaluare)}," +
                                     $"{nota.ValoareNota}," +
                                     $"{nota.DataNotarii:yyyy-MM-dd HH:mm:ss}," +
                                     $"{statut}");
                }
            }
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";

            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\""; 
            }
            return field;
        }
    }
}