using GestionDeCursosApi.Models;

namespace GestionDeCursosApi.Services
{
    public class CursoService
    {
        private List<CursoData> cursos = new List<CursoData>
        {
            new CursoData
            {
                Id = 1,
                Nombre = "Desarrollo de Aplicaciones Web",
                Docente = "Ing. Joel Barba",
                Activo = true
            },
            new CursoData
            {
                Id = 2,
                Nombre = "Matemáticas",
                Docente = "Lcda. Leonela Pibaque Choez",
                Activo = true
            },
            new CursoData
            {
                Id = 3,
                Nombre = "Física",
                Docente = "Ing. Yanza",
                Activo = false
            },
            new CursoData
            {
                Id = 4,
                Nombre = "Lenguaje",
                Docente = "Ing. Marco Piguabe",
                Activo = false
            }
        };

        public List<CursoData> GetAll()
        {
            return cursos;
        }

        public CursoData? GetById(int id)
        {
            return cursos.FirstOrDefault(c => c.Id == id);
        }

        public CursoData Add(CursoData nuevoCurso)
        {
            nuevoCurso.Id = cursos.Count > 0 ? cursos.Max(c => c.Id) + 1 : 1;
            cursos.Add(nuevoCurso);
            return nuevoCurso;
        }

        public CursoData? Update(int id, CursoData cursoActualizado)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);

            if (curso == null)
            {
                return null;
            }

            curso.Nombre = cursoActualizado.Nombre;
            curso.Docente = cursoActualizado.Docente;
            curso.Activo = cursoActualizado.Activo;

            return curso;
        }

        public CursoData? Delete(int id)
        {
            var curso = cursos.FirstOrDefault(c => c.Id == id);

            if (curso == null)
            {
                return null;
            }

            cursos.Remove(curso);
            return curso;
        }
    }
}