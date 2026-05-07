using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PontoWeb.Data;
using PontoWeb.Models;

namespace PontoWeb.Controllers
{
    public class HorariosController : Controller
    {
        private readonly AppDbContext _context;

        public HorariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Horarios
        public async Task<IActionResult> Index()
        {
            List<HorariosModel> horariosList = _context.Horarios.ToList();
            List<HorariosModel> filtrado = new List<HorariosModel>(horariosList.Count);
            int count = 0;
            var controle = default(HorariosModel);

            foreach(var row in horariosList)
            {
                if (count > 0)
                {
                    //if ( filtrado[count].Numero != filtrado[count - 1].Numero)
                    //{
                    //    filtrado.Add(row);
                    //}
                    if(filtrado.FirstOrDefault(n => n.Numero == row.Numero) == controle)
                    {
                        filtrado.Add(row);
                    }
                }

                count++;
            }

            return View(filtrado);
        }

        // GET: Horarios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Horarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(List<HorariosModel> horariosModel)
        {
            Console.WriteLine("\n\n\n Entrou "+horariosModel.Count+"\n\n\n");
            Console.WriteLine("\n\n\n");
            int count = 0;
            var Minimo = new TimeSpan(0, 0, 0);
            foreach (var Dia in horariosModel)
            {
                
                if (Dia.Entrada1 == TimeSpan.MinValue) return View(horariosModel);
                
                if (count > 0)
                {
                    Dia.Descricao = horariosModel[0].Descricao;
                    Dia.Numero = horariosModel[0].Numero;
                }

                _context.Add(Dia);
                Console.WriteLine("\n\n");
                Console.WriteLine("Horario entrada1 "+Dia.Entrada1);
                Console.WriteLine("\n\n");
                Console.WriteLine("horario saida1:  "+Dia.Saida1+"\n\n");
                count++;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Horarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var horariosModel = await _context.Horarios.FindAsync(id);
            if (horariosModel == null)
            {
                return NotFound();
            }
            var horarioId = _context.Horarios.Where(n => n.Numero == horariosModel.Numero).ToList();
            return View(horarioId);
        }

        // POST: Horarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(List<HorariosModel> horariosModel)
        {
            int count = 0;
            foreach (var Dia in horariosModel)
            {
                if (count > 0)
                {
                    Dia.Descricao = horariosModel[0].Descricao;
                    Dia.Numero = horariosModel[0].Numero;
                }

                _context.Update(Dia);

                count++;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Horarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(List<int?> id)
        {
            List<HorariosModel> horariosModel = new List<HorariosModel>(id.Count);

            //int cont = 0;
            if (id.Count < 1) return NotFound();

            foreach(var i in id)
            {
                if (i != null) 
                { 
                
                    var horario = await _context.Horarios.FindAsync(i);
                    if (horario != null)
                    {
                        _context.Horarios.Remove(horario);
                    }
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HorariosModelExists(int id)
        {
            return _context.Horarios.Any(e => e.Id == id);
        }
    }
}
