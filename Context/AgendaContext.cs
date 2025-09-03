using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Entities;
using Microsoft.EntityFrameworkCore;

namespace api.Context
{
    //Ligação com o banco de dados 
    public class AgendaContext : DbContext
    {
        //Parametro para receber a configuração, que passa para a classe pai 
        //Recebendo a configuração do banco de dados
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options)
        {

        }

        //Representa uma tabela através do DbSet
        public DbSet<Contato> Contatos { get; set; }
    }
}