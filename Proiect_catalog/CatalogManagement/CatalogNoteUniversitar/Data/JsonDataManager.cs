using System;
using System.Collections.Generic;
using System.IO; 
using System.Linq; 
using Newtonsoft.Json;
using CatalogNoteUniversitar.Models; 

namespace CatalogNoteUniversitar.Data
{
    public class JsonDataManager
    {
        private readonly string _studentsFilePath;
        private readonly string _disciplinesFilePath;
        private readonly string _gradesFilePath;

        public JsonDataManager()
        {
           
            _studentsFilePath = Path.Combine(Environment.CurrentDirectory, "students.json");
            _disciplinesFilePath = Path.Combine(Environment.CurrentDirectory, "disciplines.json");
            _gradesFilePath = Path.Combine(Environment.CurrentDirectory, "grades.json");
            InitializeFiles();
        }

        private void InitializeFiles()
        {
            if (!File.Exists(_studentsFilePath))
                File.WriteAllText(_studentsFilePath, "[]"); 
            if (!File.Exists(_disciplinesFilePath))
                File.WriteAllText(_disciplinesFilePath, "[]");
            if (!File.Exists(_gradesFilePath))
                File.WriteAllText(_gradesFilePath, "[]");
        }

     
        public List<Student> LoadStudents()
        {
            string json = File.ReadAllText(_studentsFilePath);
            return JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
        }

        public void SaveStudents(List<Student> students)
        {
            string json = JsonConvert.SerializeObject(students, Formatting.Indented); 
            File.WriteAllText(_studentsFilePath, json);
        }

  
        public List<Disciplina> LoadDiscipline()
        {
            string json = File.ReadAllText(_disciplinesFilePath);
            return JsonConvert.DeserializeObject<List<Disciplina>>(json) ?? new List<Disciplina>();
        }

        public void SaveDiscipline(List<Disciplina> discipline)
        {
            string json = JsonConvert.SerializeObject(discipline, Formatting.Indented);
            File.WriteAllText(_disciplinesFilePath, json);
        }
        public List<Nota> LoadNotes()
        {
            string json = File.ReadAllText(_gradesFilePath);
            return JsonConvert.DeserializeObject<List<Nota>>(json) ?? new List<Nota>();
        }

        public void SaveNotes(List<Nota> notes)
        {
            string json = JsonConvert.SerializeObject(notes, Formatting.Indented);
            File.WriteAllText(_gradesFilePath, json);
        }

        public void AddStudent(Student student)
        {
            var students = LoadStudents();
            students.Add(student);
            SaveStudents(students);
        }

        public void UpdateStudent(Student student)
        {
            var students = LoadStudents();
            var existingStudent = students.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent != null)
            {

                existingStudent.Nume = student.Nume;
                existingStudent.Prenume = student.Prenume;
                existingStudent.Email = student.Email;
                existingStudent.Grupa = student.Grupa;
                SaveStudents(students);
            }
        }

        public void DeleteStudent(Guid id)
        {
            var students = LoadStudents();
            students.RemoveAll(s => s.Id == id);
            SaveStudents(students);

            DeleteNotesByStudentId(id);
        }


        public void AddDisciplina(Disciplina disciplina)
        {
            var discipline = LoadDiscipline();
            discipline.Add(disciplina);
            SaveDiscipline(discipline);
        }

        public void UpdateDisciplina(Disciplina disciplina)
        {
            var discipline = LoadDiscipline();
            var existingDisciplina = discipline.FirstOrDefault(d => d.Id == disciplina.Id);
            if (existingDisciplina != null)
            {
                existingDisciplina.Nume = disciplina.Nume;
                existingDisciplina.Acronim = disciplina.Acronim;
                existingDisciplina.TipEvaluare = disciplina.TipEvaluare;
                SaveDiscipline(discipline);
            }
        }

        public void DeleteDisciplina(Guid id)
        {
            var discipline = LoadDiscipline();
            discipline.RemoveAll(d => d.Id == id);
            SaveDiscipline(discipline);
  
            DeleteNotesByDisciplinaId(id);
        }


        public void AddNota(Nota nota)
        {
            var notes = LoadNotes();
            notes.Add(nota);
            SaveNotes(notes);
        }

        public void UpdateNota(Nota nota)
        {
            var notes = LoadNotes();
            var existingNota = notes.FirstOrDefault(n => n.Id == nota.Id);
            if (existingNota != null)
            {
                existingNota.StudentId = nota.StudentId;
                existingNota.DisciplinaId = nota.DisciplinaId;
                existingNota.ValoareNota = nota.ValoareNota;
                existingNota.DataNotarii = nota.DataNotarii;
                SaveNotes(notes);
            }
        }

        public void DeleteNota(Guid id)
        {
            var notes = LoadNotes();
            notes.RemoveAll(n => n.Id == id);
            SaveNotes(notes);
        }

        public void DeleteNotesByStudentId(Guid studentId)
        {
            var notes = LoadNotes();
            notes.RemoveAll(n => n.StudentId == studentId);
            SaveNotes(notes);
        }

        public void DeleteNotesByDisciplinaId(Guid disciplinaId)
        {
            var notes = LoadNotes();
            notes.RemoveAll(n => n.DisciplinaId == disciplinaId);
            SaveNotes(notes);
        }
    }
}