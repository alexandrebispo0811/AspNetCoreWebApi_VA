using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartSchool.WebAPI.Models;

namespace SmartSchool.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlunoController : ControllerBase
    {
        public List<Aluno> Alunos = new List<Aluno>()
        {
            new Aluno() { Id = 1, Nome = "Marta", Sobrenome = "Kent", Telefone = "33225555" },
            new Aluno() { Id = 2, Nome = "Paula", Sobrenome = "Isabela", Telefone = "3354288" },
            new Aluno() { Id = 3, Nome = "Lucas", Sobrenome = "Antonia", Telefone = "55668899" },
            new Aluno() { Id = 4, Nome = "Rafa", Sobrenome = "Maria", Telefone = "6565659" }
        };

        public AlunoController() { }

        // api/aluno
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(Alunos);
        }

        // api/aluno/1
        [HttpGet("byId/{id}")]
        public IActionResult GetById(int id)
        {
            var aluno = Alunos.FirstOrDefault(a => a.Id == id);
            if (aluno == null) return BadRequest("Aluno não foi encontrado");

            return Ok(aluno);
        }

        // api/aluno/nome
        [HttpGet("byName")]
        public IActionResult GetByNome(string nome, string sobrenome)
        {
            var aluno = Alunos.FirstOrDefault(a =>
                a.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase) &&
                a.Sobrenome.Contains(sobrenome, StringComparison.OrdinalIgnoreCase)
                );

            if (aluno == null) return BadRequest("Aluno não foi encontrado");

            return Ok(aluno);
        }
        
        // api/aluno
        [HttpPost]
        public IActionResult Post(Aluno aluno)
        {
            return Ok(aluno);
        }
        
        // api/aluno
        [HttpPut("{Id}")]
        public IActionResult Put(int Id, Aluno aluno)
        {
            return Ok(aluno);
        }
        
        // api/aluno
        [HttpPatch("{Id}")]
        public IActionResult Patch(int Id, Aluno aluno)
        {
            return Ok(aluno);
        }
        
        // api/aluno
        [HttpDelete("{Id}")]
        public IActionResult Delete(int Id)
        {
            return Ok($"Aluno de id {Id} foi deletado");
        }
    }
}