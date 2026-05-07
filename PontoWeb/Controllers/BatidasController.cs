using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PontoWeb.Data;
using PontoWeb.Models;
using PontoWeb.ViewModels;
using PontoWeb.Controllers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace PontoWeb.Controllers
{

    public class BatidasController : Controller
    {
        private readonly AppDbContext _context;

        public BatidasController(AppDbContext context)
        {
            _context = context;
        }
        // GET: Batidas
        public IActionResult Index()
        {


            var Funcionarios = _context.Funcionarios.ToList();
            

            ViewBag.Funcionarios = new SelectList(Funcionarios, "Id", "Nome");
            ViewBag.FuncionariosMatricula = new SelectList(Funcionarios, "Id", "Nome");

            return View(nameof(Index), new CartaoPontoVM());
        }
        public string TraduzDiaDaSemanaAbrev(System.DayOfWeek dayOfWeek)
        {
            string DiaDaSemana;//= null;

            switch (dayOfWeek)
            {
                case DayOfWeek.Sunday:
                    DiaDaSemana = "Dom";
                    break;
                case DayOfWeek.Monday:
                    DiaDaSemana = "Seg";
                    break;
                case DayOfWeek.Tuesday:
                    DiaDaSemana = "Ter";
                    break;
                case DayOfWeek.Wednesday:
                    DiaDaSemana = "Qua";
                    break;
                case DayOfWeek.Thursday:
                    DiaDaSemana = "qui";
                    break;
                case DayOfWeek.Friday:
                    DiaDaSemana = "Sex";
                    break;
                default:
                    DiaDaSemana = "Sab";
                    break;
            }


            return DiaDaSemana;
        }
        public string TraduzDiaDaSemanaInteiro(System.DayOfWeek dayOfWeek)
        {
            string DiaDaSemana;//= null;

            switch (dayOfWeek)
            {
                case DayOfWeek.Sunday:
                    DiaDaSemana = "domingo";
                    break;
                case DayOfWeek.Monday:
                    DiaDaSemana = "segunda";
                    break;
                case DayOfWeek.Tuesday:
                    DiaDaSemana = "terca";
                    break;
                case DayOfWeek.Wednesday:
                    DiaDaSemana = "quarta";
                    break;
                case DayOfWeek.Thursday:
                    DiaDaSemana = "quinta";
                    break;
                case DayOfWeek.Friday:
                    DiaDaSemana = "sexta";
                    break;
                default:
                    DiaDaSemana = "sabado";
                    break;
            }


            return DiaDaSemana;
        }
        //[HttpPut("{FuncionarioId}")]
        public async Task<IActionResult> Atualizar(int FuncionarioId, DateOnly Inicial, DateOnly Final)
        {
            if (FuncionarioId <=0) return RedirectToAction(nameof(Index));

            var Funcionarios = await _context.Funcionarios.FindAsync(FuncionarioId);

            if (Funcionarios == null) return RedirectToAction(nameof(Index));
            
            List<CartaoPontoModel> batidas = _context.CartaoPonto.Where(i => i.FuncionarioId == Funcionarios.Id)
                .ToList();
            batidas = batidas.Where(reg => reg.Data >= Inicial).ToList();
            batidas = batidas.Where(reg => reg.Data <= Final).ToList();

            var CartaoPonto = new CartaoPontoVM
            {
                DataInicio = Inicial,
                DataFim = Final,
                FuncionarioId = FuncionarioId
            };
            CartaoPonto.Dias = new List<CartaoDiaViewModel>(batidas.Count);

            

            int n = 0;

            foreach(var item in batidas)
            {
                CartaoPonto.Dias.Insert(n, new CartaoDiaViewModel
                {
                    Data = item.Data,
                    E1 = item.Entrada1,
                    E2 = item.Entrada2,
                    E3 = item.Entrada3,
                    E4 = item.Entrada4,
                    E5 = item.Entrada5,
                    S1 = item.Saida1,
                    S2 = item.Saida2,
                    S3 = item.Saida3,
                    S4 = item.Saida4,
                    S5 = item.Saida5,
                    Compensado = item.Compensado,
                    AlmocoLivre = item.AlmocoLivre,
                    Folga = item.Folga,
                    Neutro = item.Neutro,
                    DiaSemana = TraduzDiaDaSemanaAbrev(item.Data.DayOfWeek)
                });
                n++;
            }
            var FuncionariosList = _context.Funcionarios.ToList();

            ViewBag.Funcionarios = new SelectList(FuncionariosList, "Id", "Nome");
            ViewBag.FuncionariosMatricula = new SelectList(FuncionariosList, "Id", "Nome");


            return View(nameof(Index), CartaoPonto);
        }

        // GET: Batidas/Create
        public IActionResult Create()
        {
            ViewData["FuncionarioId"] = new SelectList(_context.Funcionarios, "Id", "Id");
            return View();
        }

        // POST: Batidas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FuncionarioId,DataHora,Origem,EquipamentoId,Nsr,Manual,Observacao")] RegistrosModel batidasModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(batidasModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["FuncionarioId"] = new SelectList(_context.Funcionarios, "Id", "Id", batidasModel.FuncionarioId);
            return View(batidasModel);
        }

        // POST: Batidas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int FuncionarioId, CartaoPontoVM Batidas/*, bool Compensado, bool AlmocoLivre, bool Folga, bool Neutro*/)
        {
            Console.WriteLine("\n Entrou \n");
            foreach (var batida in Batidas.Dias)
            {
                Console.WriteLine(batida.Compensado);
                Console.WriteLine("\n");

                Console.WriteLine(batida.AlmocoLivre);
                Console.WriteLine("\n");
                Console.WriteLine(batida.Folga  );
                Console.WriteLine("\n");
                Console.WriteLine(batida.Neutro);
                Console.WriteLine("\n");
            }

            int n = 0;
            foreach (var dia in Batidas.Dias)
            {
                Console.WriteLine("\nPassou "+n+1+" vez\n");
                var cartaoList = _context.CartaoPonto.Where(i => i.FuncionarioId == FuncionarioId);
                if (cartaoList == null)
                {
                    Console.WriteLine("\n cartao is null no Where\n");
                    return View(nameof(Index), Batidas);
                }
                var cartao = cartaoList.FirstOrDefault(d => d.Data == dia.Data);
                if (cartao == null)
                {
                    Console.WriteLine("\n cartao is null no FirstOrDefault\n");
                    Console.WriteLine("\n Data === "+dia.Data+"\n");

                    return View(nameof(Index), Batidas);
                }
                cartao.Data = dia.Data;
                cartao.Entrada1 = dia.E1;
                cartao.Entrada2 = dia.E2;
                cartao.Entrada3 = dia.E3;
                cartao.Entrada4 = dia.E4;
                cartao.Entrada5 = dia.E5;
                cartao.Saida1 = dia.S1;
                cartao.Saida2 = dia.S2;
                cartao.Saida3 = dia.S3;
                cartao.Saida4 = dia.S4;
                cartao.Saida5 = dia.S5;
                cartao.Compensado = dia.Compensado;
                cartao.AlmocoLivre = dia.AlmocoLivre;
                cartao.Folga = dia.Folga;
                cartao.Neutro = dia.Neutro;
                cartao.FuncionarioId = FuncionarioId;

                

                _context.CartaoPonto.Update(cartao);
            }
            _context.SaveChanges();

            
            
            return RedirectToAction(nameof(Index), Batidas);
        }

        // GET: Batidas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var batidasModel = await _context.Registros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (batidasModel == null)
            {
                return NotFound();
            }

            return View(batidasModel);
        }

        // POST: Batidas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var batidasModel = await _context.Registros.FindAsync(id);
            if (batidasModel != null)
            {
                _context.Registros.Remove(batidasModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BatidasModelExists(int id)
        {
            return _context.Registros.Any(e => e.Id == id);
        }
    }
}
